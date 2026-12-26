#!/usr/bin/env -S uv run --script
# /// script
# requires-python = ">=3.11,<3.14"
# dependencies = ["kokoro-onnx==0.6.1", "piper-tts==1.9.2", "faster-whisper==1.2.1", "huggingface_hub", "num2words", "soundfile", "soxr"]
# ///
"""Records sentences in English, German and French, each in a voice of its own. tools/speech.py runs this.

Reads lines of "language, file to write, sentence" with tabs between them. The models run on this machine and only get
the text. A speech recogniser listens to each sentence, and the reading closest to the text is kept. The German voice
varies by itself. Kokoro says a sentence the same way every time, so each try has its own speed. A sentence that was not
understood is listed by tools/speech.py for a person to hear. Needs ffmpeg.
"""
import difflib
import os
import re
import subprocess
import sys
import urllib.request
from pathlib import Path

KOKORO = "https://github.com/thewh1teagle/kokoro-onnx/releases/download/model-files-v1.0/"
VOICES = {"en": ("bf_emma", "en-gb"), "fr": ("ff_siwis", "fr-fr")}  # Kokoro, Apache 2.0
GERMAN = "de/de_DE/thorsten/high/de_DE-thorsten-high.onnx"  # Piper, trained on a voice given away as CC0
SPEED = 0.9  # a little slower than normal, as they are heard by beginners
# Below 1.0, Kokoro puts a sound in front, so "cow" is heard as "a cow". The reading is slowed down afterwards instead.
KOKORO_SPEEDS = [1.0, 1.1, 1.2, 1.05, 1.15]
TAKES = 5
CLOSE_ENOUGH = 0.95
MODELS = Path(os.environ.get("FUNDAMENT_VOICES", Path.home() / ".cache" / "fundament-voices"))


def fetched(name: str) -> str:
    target = MODELS / name
    if not target.exists():
        MODELS.mkdir(parents=True, exist_ok=True)
        partial = target.with_suffix(".part")
        urllib.request.urlretrieve(KOKORO + name, partial)
        partial.rename(target)
    return str(target)


def slower(audio, rate: int):
    import numpy

    done = subprocess.run(["ffmpeg", "-v", "error", "-f", "f32le", "-ar", str(rate), "-ac", "1", "-i", "-",
                           "-af", f"atempo={SPEED}", "-f", "f32le", "-"],
                          input=audio.astype("float32").tobytes(), check=True, capture_output=True)
    return numpy.frombuffer(done.stdout, "float32")


def letters(text: str, language: str) -> str:
    from num2words import num2words

    text = re.sub(r"\d+", lambda m: num2words(int(m[0]), lang=language), text.lower())
    return re.sub(r"[\W_]", "", text)


def main() -> None:
    import numpy
    import soundfile
    import soxr
    from faster_whisper import WhisperModel

    kokoro = german = None

    def say(sentence: str, language: str, take: int) -> tuple:
        nonlocal kokoro, german
        if language != "de":
            if kokoro is None:
                from kokoro_onnx import Kokoro

                kokoro = Kokoro(fetched("kokoro-v1.0.onnx"), fetched("voices-v1.0.bin"))
            voice, accent = VOICES[language]
            # A word it takes for another language gets a mark, such as "(en)", which would be read aloud.
            sounds = re.sub(r"\([a-z-]+\)", "", kokoro.tokenizer.phonemize(sentence, accent))
            return kokoro.create(sounds, voice=voice, speed=KOKORO_SPEEDS[take], is_phonemes=True)
        from huggingface_hub import hf_hub_download
        from piper_tts import PiperVoice, SynthesisConfig

        if german is None:
            hf_hub_download("rhasspy/piper-voices", f"{GERMAN}.json")
            german = PiperVoice.load(hf_hub_download("rhasspy/piper-voices", GERMAN))
        chunks = list(german.synthesize(sentence, SynthesisConfig(length_scale=1 / SPEED)))
        return numpy.concatenate([c.audio_float_array for c in chunks]), chunks[0].sample_rate

    listener = WhisperModel("small", device="cpu", compute_type="int8")
    for line in sys.stdin.read().splitlines():
        language, file, sentence = line.split("\t")
        best = (-1.0, "", None, 0)
        for take in range(TAKES):
            audio, rate = say(sentence, language, take)
            quiet = numpy.zeros(4800, "float32")  # it hears a short word better with silence around it
            heard = " ".join(s.text.strip() for s in listener.transcribe(
                numpy.concatenate([quiet, soxr.resample(audio, rate, 16000), quiet]),
                language=language, without_timestamps=True)[0])
            score = difflib.SequenceMatcher(None, letters(heard, language), letters(sentence, language), autojunk=False).ratio()
            best = max(best, (score, heard, audio, rate), key=lambda b: b[0])
            if score >= CLOSE_ENOUGH:
                break
        score, heard, audio, rate = best
        target = Path(file)
        partial = target.with_suffix(".part")
        soundfile.write(partial, audio if language == "de" else slower(audio, rate), rate, format="WAV")
        target.with_suffix(".txt").write_text(f"{score:.2f}\t{sentence}\t{heard}\n", "utf-8")
        partial.rename(target)
        print(f"{score:.2f} {language} {sentence} | {heard}", flush=True)


if __name__ == "__main__":
    main()
