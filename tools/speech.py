#!/usr/bin/env -S uv run --script
# /// script
# requires-python = "==3.11.*"
# dependencies = ["chatterbox-tts==0.1.7", "setuptools<80", "num2words", "soundfile"]
# ///
"""Records the texts that have no recording. The Danish voice is Nic from Røst v3.

  uv run tools/speech.py             the texts in the modules
  uv run tools/speech.py --animals   other options are passed on to tools/speech.cs

The model runs on this machine and only gets the text. Each sentence is read up to TAKES times,
and a speech recogniser picks the reading closest to the text. Sentences that never came close
are listed at the end, so a person can listen to them.
Once the models are downloaded, HF_HUB_OFFLINE=1 saves asking Hugging Face about them. Finished sentences are
kept in ~/.cache/fundament-speech, so a run that was stopped carries on where it left off.
Words marked as English, German or French are recorded by tools/speech_foreign.py, which needs uv.
Needs dotnet, ffmpeg and about 8 GB of memory. The jobs share the models, one job per processor core.
"""
import argparse
import difflib
import hashlib
import multiprocessing
import os
import re
import subprocess
from pathlib import Path
from typing import NamedTuple

VOICE_MODEL = "CoRal-project/roest-v3-chatterbox-500m"
VOICE_SAMPLE = "audio_samples/00_nic_00_t0.8_p0.95_e0.5_c0.5_m0.05_r2.0.wav"
LISTENER = "CoRal-project/roest-v3-wav2vec2-315m"
TAKES = 5
CLOSE_ENOUGH = 0.9
NEARLY = 0.8  # enough from the third reading on, but still listed
PAUSE = 0.3
BREATH = 0.12  # where the voice changes inside a sentence
FOREIGN = {"en": "bf_emma", "de": "thorsten-high", "fr": "ff_siwis"}  # a new voice makes new files
LARGE = [(18, "trillion"), (15, "billiard"), (12, "billion"), (9, "milliard"), (6, "million"), (3, "tusind"), (2, "hundrede")]
os.environ.setdefault("TQDM_DISABLE", "1")
# Latin names, with the spelling that makes the voice say them as they are said in Danish.
NAMES = dict(line.split("\t") for line in Path(__file__).with_name("speech-names.tsv").read_text("utf-8").splitlines())
SHORT = {"m/s": "meter i sekundet", "km/t": "kilometer i timen", "=": "er lig med",
         "USA": "u es a", "SI": "es i", "LED": "el e de", "DNA": "de en a", "RNA": "er en a",
         "m/s²": "meter i sekundet i sekundet", "N/cm²": "newton per kvadratcentimeter",
         "mm²": "kvadratmillimeter", "cm²": "kvadratcentimeter", "m²": "kvadratmeter", "km²": "kvadratkilometer",
         "cm³": "kubikcentimeter", "dm³": "kubikdecimeter", "m³": "kubikmeter",
         "mm": "millimeter", "cm": "centimeter", "dm": "decimeter", "km": "kilometer", "kg": "kilo", "hPa": "hektopascal",
         "f.eks.": "for eksempel", "bl.a.": "blandt andet", "osv.": "og så videre", "dvs.": "det vil sige",
         "ca.": "cirka", "kl.": "klokken", "pr.": "per", "nr.": "nummer", "+": "plus",
         # The German letters by themselves. The Danish voice does not know them.
         "Ä": "æ", "ä": "æ", "Ö": "ø", "ö": "ø", "Ü": "y", "ü": "y", "ß": "es sæt", "ẞ": "es sæt",
         # Read as it is written, a lone é is heard as i.
         "É": "e", "é": "e",
         # Iron and "dissolved in water" in a formula are spelt, not read as words.
         "Fe": "æf e", "aq": "a ku", "Aq": "A ku", "J": "jåd"}
LETTERS = dict(zip("ABCDEFGHIJKLMNOPQRSTUVWXYZÆØÅ",
                   "a be ce de e æf ge hå i jåd kå æl æm æn o pe ku ær æs te u ve dobbeltve eks y sæt æ ø å".split()))
SPELT = r"\b(?:[ACGTU]{3}|AB|AC|AA|BC|CO|OH|HO|FN|VM|EM|UV|GPS|HB|HCl|KBr|NaCl|KCl)\b"  # the genetic code, and abbreviations
ROMAN = {"C": "ce", "X": "eks", "V": "ve", "I": "i"}
NOT_COUNTED = "og|er|plus|minus|gange|delt|med|i|til|fra|mere|mindre|større|under|over|uden|på|af|ad|for|eller|lig|giver|bliver|blev|tilbage|hver"
NEUTER = "ton|kiloton|megaton|mol|gram|kilogram|kilo|milligram|riskorn|felt|tal|sekund|minut|lag|træk|år|glas"
MEASURED = "gange|gram|kilogram|milligram|meter|kilometer|liter|kroner|elektroner|punkter|korn|år|ton|sekunder|omgange"
DECADES = ["tyverne", "trediverne", "fyrrerne", "halvtredserne", "tresserne", "halvfjerdserne", "firserne", "halvfemserne"]
CACHE = Path.home() / ".cache" / "fundament-speech"


def spelt(text: str) -> str:
    digits = text.translate(str.maketrans("₀₁₂₃₄₅₆₇₈₉", "0123456789", "()"))
    return " ".join(LETTERS.get(part.upper(), part) for part in re.findall(r"\d+|\w", digits))


def spoken(text: str) -> str:
    """The text as it is said: numbers and abbreviations written out."""
    from num2words import num2words

    if text in NAMES:
        name = NAMES[text]
        return f"{name[0].upper()}{name[1:]}."  # the full stop keeps the voice from trailing off
    for name, said in NAMES.items():
        text = re.sub(rf"\b{name}\b", said, text)
    text = text.replace("’", "'").replace("…", ",").replace("−", "minus ")
    text = re.sub(r"\(\s*(s|l|g|aq)\s*\)", r" \1", text)  # the state of a substance, as in Fe(s)
    # CO₂ is "ce o to", and so is CO2. PAX6 is a word with a number.
    text = re.sub(r"\b(?:\(?[A-Z][a-z]?\)?[₀-₉]*)*[₀-₉](?:[A-Z][a-z]?[₀-₉]*)*|\bCO2\b", lambda m: spelt(m[0]), text)
    text = re.sub(SPELT, lambda m: spelt(m[0]), text)
    text = re.sub(r"(?<=[A-Z])(?=\d)", " ", text)
    for short, said in SHORT.items():
        text = re.sub(rf"(?<!\w){re.escape(short)}(?!\w)", said, text)
    text = re.sub(r"\b[CXVI]{3,}\b", lambda m: " ".join(ROMAN[letter] for letter in m[0]), text)
    text = re.sub(r"\b\d{1,3}(?:\.\d{3})+\b", lambda m: m[0].replace(".", ""), text)  # 98.999 is one number
    # 14.40 is a time: "fjorten fyrre". 10.00 is just "ti".
    text = re.sub(r"\b(\d{1,2})\.([0-5])(\d)\b(?![\d.]*\d)",
                  lambda m: m[1] if m[2] + m[3] == "00" else f"{m[1]} {'0 ' if m[2] == '0' else m[2]}{m[3]}", text)
    text = re.sub(r"\bkr\.(?=\s+[A-ZÆØÅ]|$)", "kroner.", text)
    text = re.sub(r"\b1 kr\.", "en krone", text)
    text = re.sub(r"\bkr\.", "kroner", text)
    def ordinal(n: int) -> str:
        return re.sub(r"(?<=[sr])ende$", "indstyvende", num2words(n, lang="da", to="ordinal")) if n >= 50 else num2words(n, lang="da", to="ordinal")

    text = re.sub(r"[»«]", "", text)
    text = re.sub(r"\b(\d*)x\b", lambda m: f"{m[1]} eks".strip(), text)  # 2x is "to eks"
    # "1 bolle" is "en bolle", but "rest 1" and "1 plus 2" are "et", and so is "1 gram".
    text = re.sub(rf"\b1 (?!(?:{NOT_COUNTED}|{NEUTER})\b)(?=[a-zæøå])", "en ", text)

    def year(n: str) -> str:
        return f"{number(int(n[:2]))} hundrede" + (f" og {number(int(n[2:]))}" if n[2:] != "00" else "")

    def number(n: int) -> str:
        """Large numbers in separate words: the voice stumbles over "ettusindeogfemhundrede"."""
        if n < 100:
            return num2words(n, lang="da").replace(" ", "")
        zeros, name = next((z, name) for z, name in LARGE if n >= 10 ** z)
        count, rest = divmod(n, 10 ** zeros)
        if zeros < 6:
            head = f"{'et' if count == 1 else number(count)} {name}"
        else:
            head = f"en {name}" if count == 1 else f"{number(count)} {name}er"
        return head if not rest else f"{head} {'og ' if rest < 100 else ''}{number(rest)}"

    # "i 1982" is "nitten hundrede og toogfirs", and "1790'erne" is "sytten hundrede og halvfemserne".
    text = re.sub(r"\b(1[1-9])([2-9])0'erne\b",
                  lambda m: f"{number(int(m[1]))} hundrede og {DECADES[int(m[2]) - 2]}", text)
    text = re.sub(rf"\b((?:i|omkring|siden) )((?:1[1-9]\d\d(?:, | og )?)+)(?! ?(?:{MEASURED}))(?!\d)",
                  lambda m: m[1] + re.sub(r"\d{4}", lambda y: year(y[0]), m[2]), text, flags=re.IGNORECASE)
    text = re.sub(r"(\d+)'ere\b", lambda m: f"{number(int(m[1]))}re", text)
    # "den 29. februar" and "den 3., 10. og 17."
    text = re.sub(r"\b(\d{1,2})\.(?=,| og \d| (?!eks\b)[a-zæøå])", lambda m: ordinal(int(m[1])), text)
    text = re.sub(r"(\d+),(\d+)", lambda m: f"{m[1]} komma {' '.join(m[2])}", text)
    return re.sub(r"\d+", lambda m: number(int(m.group())), text)


class Piece(NamedTuple):
    """What one voice says in one go."""
    language: str
    text: str


def split(text: str) -> list[str]:
    return [s for s in re.split(r"(?<=[.?!])\s+", text.strip()) if s]


def pieces(text: str) -> list[tuple[Piece, float]]:
    """What is said, and the pause after it. A sentence such as "Sig {en:Hello}." is cut where the voice changes."""
    runs = re.split(r"\{((?:en|de|fr):[^{}]*)\}", text)
    if len(runs) == 1:
        return [(Piece("da", s), PAUSE) for s in split(spoken(text))]
    found = []
    for n, run in enumerate(runs):
        if n % 2:
            language, said = run.split(":", 1)
            found += [(Piece(language, s if s[-1] in ".?!" else f"{s}."), PAUSE if s[-1] in ".?!" else BREATH)
                      for s in split(said)]
            continue
        # What stands right after a mark, such as a full stop, belongs to the sentence before.
        after = re.match(r"[\W_]*", run)[0]
        if found and re.search(r"[.?!]", after):
            found[-1] = (found[-1][0], PAUSE)
        found += [(Piece("da", f"{s[0].upper()}{s[1:]}" + ("" if s[-1] in ".?!,:" else ",")), PAUSE if s[-1] in ".?!" else BREATH)
                  for s in split(spoken(run[len(after):]))]
    return found


def cached(piece: Piece) -> Path:
    voice = VOICE_SAMPLE if piece.language == "da" else FOREIGN[piece.language]
    key = hashlib.sha256(f"{voice}\n{piece.text}".encode()).hexdigest()[:16]
    return CACHE / f"{key}.wav"


def letters(text: str) -> str:
    """The letters, with spellings that sound alike written alike, so Latin names can be compared."""
    text = text.lower().replace("é", "e")
    for spelling, sound in (("ph", "f"), ("th", "t"), ("ch", "k"), ("hv", "v"), ("x", "ks"), ("c", "k"), ("ü", "y")):
        text = text.replace(spelling, sound)
    return re.sub(r"(.)\1", r"\1", re.sub(r"[^a-zæøå]", "", text))


def load() -> None:
    global torch, voice, listener, listener_tokens, listener_input
    import torch
    from chatterbox.mtl_tts import ChatterboxMultilingualTTS
    from huggingface_hub import hf_hub_download, snapshot_download
    from transformers import Wav2Vec2CTCTokenizer, Wav2Vec2FeatureExtractor, Wav2Vec2ForCTC

    torch.set_num_threads(1)  # the jobs are forked, and forking is only safe without threads
    folder = snapshot_download(VOICE_MODEL, allow_patterns=["*.pt", "t3_mtl23ls_v2.safetensors", "*.json"])
    allow_short_texts()
    voice = ChatterboxMultilingualTTS.from_local(folder, "cpu")
    voice.prepare_conditionals(hf_hub_download(VOICE_MODEL, VOICE_SAMPLE))
    listener = Wav2Vec2ForCTC.from_pretrained(LISTENER).float().eval()
    listener_tokens = Wav2Vec2CTCTokenizer.from_pretrained(LISTENER)
    listener_input = Wav2Vec2FeatureExtractor.from_pretrained(LISTENER)


def allow_short_texts() -> None:
    """Lets the voice say a text of one or two letters, such as "En".

    The voice has a check for words said twice, and it looks at all but the last five tokens of the text.
    With so short a text there are none, and the check stops with an IndexError. No word can be said twice
    there, so only the other sign of a bad ending is kept: the last sound going on for too long.
    """
    from chatterbox.models.t3.inference.alignment_stream_analyzer import AlignmentStreamAnalyzer

    step = AlignmentStreamAnalyzer.step

    def forgiving_step(self, logits, next_token=None):
        try:
            return step(self, logits, next_token=next_token)
        except IndexError:
            self.curr_frame_pos += 1
            if self.alignment[self.completed_at:, -3:].sum(dim=0).max() >= 5:
                logits = torch.full_like(logits, -(2**15))
                logits[..., self.eos_idx] = 2**15
            return logits

    AlignmentStreamAnalyzer.step = forgiving_step


def hear(audio) -> str:
    import torchaudio

    audio = torchaudio.functional.resample(audio, voice.sr, 16000)
    audio = torch.nn.functional.pad(audio, (4000, 4000))
    values = listener_input(audio.numpy(), sampling_rate=16000, return_tensors="pt").input_values
    with torch.no_grad():
        return listener_tokens.decode(listener(values).logits.argmax(-1)[0])


def record(piece: Piece) -> tuple[str, float, str]:
    import soundfile

    sentence, best = piece.text, (-1.0, "", None)
    for take in range(TAKES):
        torch.manual_seed(take)
        try:
            audio = voice.generate(sentence, language_id="da", temperature=0.6, top_p=0.95).squeeze(0)
        except IndexError:  # the model stopped before it said anything
            continue
        heard = hear(audio)
        score = difflib.SequenceMatcher(None, letters(spoken(heard)), letters(sentence), autojunk=False).ratio()
        print(f"  take {take + 1} {score:.2f} {len(audio) / voice.sr:.1f}s {heard}", flush=True)
        if score > best[0]:
            best = (score, heard, audio)
        if best[0] >= (CLOSE_ENOUGH if take < 2 else NEARLY):
            break
    score, heard, audio = best
    if audio is None:
        return sentence, 0.0, ""
    target = cached(piece)
    partial = target.with_suffix(".part")
    soundfile.write(partial, audio.numpy(), voice.sr, format="WAV")
    partial.with_suffix(".txt").write_text(f"{score:.2f}\t{sentence}\t{heard}\n")
    partial.rename(target)
    return sentence, score, heard


def record_foreign(todo: list[Piece]) -> None:
    lines = "".join(f"{p.language}\t{cached(p)}\t{p.text}\n" for p in todo)
    # HF_HUB_OFFLINE is set by someone who has the Danish models, and says nothing about these.
    env = {name: value for name, value in os.environ.items() if name != "HF_HUB_OFFLINE"}
    subprocess.run(["uv", "run", "--script", str(Path(__file__).with_name("speech_foreign.py"))],
                   input=lines, text=True, encoding="utf-8", env=env, check=True)


def join(parts: list[tuple[Path, float]], target: Path, voices_differ: bool) -> None:
    """Trims each piece, sets the pause after it, and evens out the loudness."""
    import numpy
    import soundfile

    joined, rate = [], 24000
    for part, pause in parts:
        audio, own_rate = soundfile.read(part, dtype="float32")
        if own_rate != rate:  # the German voice
            import torch
            import torchaudio

            audio = torchaudio.functional.resample(torch.from_numpy(audio), own_rate, rate).numpy()
        if voices_differ:  # and they are not equally loud
            audio = audio * (0.08 / max(1e-4, float(numpy.sqrt(numpy.mean(audio[numpy.abs(audio) > 0.006] ** 2)))))
        loud = numpy.flatnonzero(numpy.abs(audio) > 0.006)
        margin = int(0.05 * rate)
        joined += [audio[max(0, loud[0] - margin):loud[-1] + margin], numpy.zeros(int(pause * rate), "float32")]
    target.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run(
        ["ffmpeg", "-y", "-v", "error", "-f", "f32le", "-ar", str(rate), "-ac", "1", "-i", "-",
         "-af", "loudnorm=I=-18:TP=-2", "-ar", "24000", "-b:a", "32k", "-map_metadata", "-1", str(target)],
        input=numpy.concatenate(joined).tobytes(), check=True)


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--jobs", type=int, default=os.cpu_count() or 1)
    parser.add_argument("--finished", action="store_true", help="only make files from sentences already recorded")
    parser.add_argument("--first", default="", help="modules to record before the others, such as laese-ord,taelle")
    parser.add_argument("--share", default="1/1", help="record only this part of the sentences, such as 3/20, and make no files")
    parser.add_argument("--recorded", type=Path, help="a list of files another machine has recorded, so they are left out")
    options, passed_on = parser.parse_known_args()

    # Without --no-cache, a build from before the domain library changed is used again.
    listing = subprocess.run(["dotnet", "run", "--no-cache", "tools/speech.cs", "--", *passed_on],
                             check=True, capture_output=True, text=True).stdout
    missing = [line.split("\t", 1) for line in listing.splitlines() if line.startswith("content/speech/")]
    # A single sound, such as /s/, has to be recorded by a person.
    missing = [(file, text) for file, text in missing if not re.fullmatch(r"/.+/", text.strip())]
    def texts_of(modules: list[Path]) -> str:
        return re.sub(r"\s+", " ", " ".join(m.read_text("utf-8") for m in modules))

    first = texts_of([Path(f"content/modules/{name}.ttl") for name in options.first.split(",") if name])
    everything = texts_of(list(Path("content/modules").glob("*.ttl")))
    # The app puts "Ja." and the like in front of some texts, so a text is known by its last sentence.
    # Texts outside the modules, such as the names of the buttons, are met on every page.
    last = {text: re.split(r"(?<=[.?!])\s+", text.strip())[-1] for _, text in missing}
    # The list comes in the order of the disk, which differs between machines. All shares need the same order,
    # or some sentences are recorded twice and others by nobody, so the name of the file decides.
    missing.sort(key=lambda m: (0 if last[m[1]] in first or last[m[1]] not in everything else 1, m[0]))

    CACHE.mkdir(parents=True, exist_ok=True)
    elsewhere = set(options.recorded.read_text().split()) if options.recorded else set()
    todo = [p for p in dict.fromkeys(p for _, text in missing for p, _ in pieces(text)) if not cached(p).exists() and cached(p).name not in elsewhere]
    # Every share gets some of the first sentences, so the texts that matter most are ready first.
    share, shares = map(int, options.share.split("/"))
    todo = todo[share - 1::shares]
    print(f"{len(missing)} texts, {len(todo)} sentences to record", flush=True)

    foreign = [p for p in todo if p.language != "da"]
    todo = [p for p in todo if p.language == "da"]
    if foreign and not options.finished:
        record_foreign(foreign)
    if todo and not options.finished:
        load()
        # The model keeps some memory for every sentence, so each job starts afresh now and then.
        with multiprocessing.get_context("fork").Pool(options.jobs, maxtasksperchild=20) as pool:
            for n, (sentence, score, heard) in enumerate(pool.imap_unordered(record, todo), 1):
                print(f"{n}/{len(todo)} {score:.2f} {sentence} | {heard}", flush=True)

    if shares > 1:
        return
    unsure, waiting = {}, 0
    for file, text in missing:
        said = pieces(text)
        parts = [cached(p) for p, _ in said]
        if not all(p.exists() for p in parts):
            waiting += 1
            continue
        join([(cached(p), pause) for p, pause in said], Path(file), any(p.language != "da" for p, _ in said))
        for part in parts:
            score, sentence, heard = part.with_suffix(".txt").read_text().rstrip("\n").split("\t")
            if float(score) < CLOSE_ENOUGH:
                unsure[sentence] = (float(score), heard, file)
    print(f"{len(missing) - waiting} files made, {waiting} texts still without")
    print(f"\n{len(unsure)} sentences to listen to:")
    for sentence, (score, heard, file) in sorted(unsure.items(), key=lambda x: x[1]):
        print(f"{score:.2f}\t{file}\t{sentence}\t{heard}")


if __name__ == "__main__":
    main()
