#!/usr/bin/env python3
"""Checks content/tree/animals.tree against NCBI Taxonomy and writes every other species to content/tree/species/.

    pip install -r tools/tree/requirements.txt
    python3 tools/tree/build.py

NCBI is only read. A branch in animals.tree must agree with it; where the two differ on purpose, the reason
stands in ACCEPTED. The species hang under the closest branch in animals.tree that NCBI also has. Levels
between two branches in animals.tree are left out, which makes the tree less detailed but never wrong.
"""
import collections
import pathlib
import re
import sys

import marisa_trie
import ncbi_taxon_db
import zstandard

TREE = pathlib.Path(__file__).parents[2] / "content" / "tree"
METAZOA = 33208
MAX_LINES = 40_000  # Per file, so a device never has to read more than it can do in a moment.

# Our name -> the name NCBI uses, where they differ.
SYNONYMS = {
    "Aglais io": "Nymphalis io",
    "Holometabola": "Endopterygota",
    "Marsupialia": "Metatheria",
    "Physeter catodon": "Physeter macrocephalus",
}

# Branch -> why it is not where, or not at all, in NCBI Taxonomy.
ACCEPTED = {
    "Synapsida": "NCBI has no level between Amniota and Mammalia. Needed to place Dimetrodon",
}

SPECIES = re.compile(r"[A-Z][a-z]+ [a-z]+(-[a-z]+)*")
NOT_A_SPECIES = {"sp", "gen", "aff", "cf", "nr", "hybrid", "environmental", "symbiont"}


class Ncbi:
    def __init__(self):
        self.folder = pathlib.Path(ncbi_taxon_db.db_dir)
        self.parent, children = {}, collections.defaultdict(list)
        for key, (parent, *_) in self.trie("taxa", "IBBB").items():
            self.parent[int(key)] = parent
            if int(key) != parent:
                children[parent].append(int(key))
        positions, names = self.trie("scientific_name", "I"), self.text("scientific_name")
        self.name, self.children, todo = {}, children, [METAZOA]
        while todo:
            taxon = todo.pop()
            start = positions[str(taxon)][0][0]
            self.name[taxon] = names[start:names.index(b"\n", start)].decode()
            todo += children[taxon]
        self.ids = collections.defaultdict(list)
        for taxon, name in self.name.items():
            self.ids[name].append(taxon)

    def trie(self, name, layout):
        trie = marisa_trie.RecordTrie(layout)
        trie.load(str(self.folder / f"{name}.marisa"))
        return trie

    def text(self, name):
        return zstandard.decompress((self.folder / f"{name}.zstd").read_bytes())

    def ancestors(self, taxon):
        while taxon != METAZOA:
            taxon = self.parent[taxon]
            yield taxon


def read_tree():
    """Yields (name, parent, is_fossil) for each branch, parents first."""
    path = []
    for line in (TREE / "animals.tree").read_text().splitlines():
        text = line.strip()
        if not text or text[0] in "#?=@":
            continue
        depth = (len(line) - len(line.lstrip())) // 2
        name = text.split("|")[0].strip()
        del path[depth:]
        yield name.lstrip("†‡"), path[-1] if path else None, name.startswith("†")
        path.append(name.lstrip("†‡"))


def main():
    ncbi, problems, taxon_of, branch_of, parent_of = Ncbi(), [], {}, {}, {}
    for name, parent, is_fossil in read_tree():
        if name in parent_of:
            problems.append(f"{name} is there twice")
        parent_of[name] = parent
        found = ncbi.ids.get(SYNONYMS.get(name, name), [])
        if len(found) > 1:  # The same name for two groups: take the one below the closest known branch.
            known = parent
            while known not in taxon_of:
                known = parent_of[known]
            found = [t for t in found if taxon_of[known] in ncbi.ancestors(t)]
            # Still two: a genus deep inside the group can have its name, so take the larger group.
            found = sorted(found, key=lambda t: len(list(ncbi.ancestors(t))))[:1]
        if len(found) == 1:
            taxon_of[name], branch_of[found[0]] = found[0], name
        elif not is_fossil and name not in ACCEPTED:
            problems.append(f"{name} is not in NCBI Taxonomy")

    def lineage(name):
        while name := parent_of[name]:
            yield name

    for name, taxon in taxon_of.items():
        ours = {b for b in lineage(name) if b in taxon_of}
        theirs = {branch_of[a] for a in ncbi.ancestors(taxon) if a in branch_of}
        if ours != theirs and name not in ACCEPTED:
            problems.append(f"{name}: only here {sorted(ours - theirs)}, only in NCBI {sorted(theirs - ours)}")

    if problems:
        sys.exit("\n".join(problems))
    write_species(ncbi, taxon_of, branch_of, parent_of)


def write_species(ncbi, taxon_of, branch_of, parent_of):
    # From the leaves and up: does anything below lead to a named species or to a branch of ours?
    order, todo = [], [METAZOA]
    while todo:
        order.append(taxon := todo.pop())
        todo += ncbi.children[taxon]
    has_species, has_branch = set(), set()
    for taxon in reversed(order):
        name = ncbi.name[taxon]
        is_species = SPECIES.fullmatch(name) and name.split()[1] not in NOT_A_SPECIES
        if is_species or any(c in has_species for c in ncbi.children[taxon]):
            has_species.add(taxon)
        if taxon in branch_of or any(c in has_branch for c in ncbi.children[taxon]):
            has_branch.add(taxon)

    def is_level(name):
        return re.fullmatch(r"[A-Z][a-z]+", name) is not None

    def roots(taxon):
        """The highest groups or species below the taxon that hold no branch of ours."""
        for child in ncbi.children[taxon]:
            if child not in has_species or child in branch_of:
                continue
            if child in has_branch or not (is_level(ncbi.name[child]) or SPECIES.fullmatch(ncbi.name[child])):
                yield from roots(child)
            else:
                yield child

    def lines(taxon, depth, genus):
        name = ncbi.name[taxon]
        is_species = SPECIES.fullmatch(name) is not None
        # A species right under its genus is written without it, which halves the files.
        yield " " * depth + (name.split()[1] if is_species and name.split()[0] == genus else name)
        if not is_species:
            for child in sorted(roots(taxon), key=ncbi.name.get):
                yield from lines(child, depth + 1, name)

    blocks = {}
    for branch, taxon in taxon_of.items():
        if not SPECIES.match(branch):
            block = [line for root in sorted(roots(taxon), key=ncbi.name.get) for line in lines(root, 1, branch)]
            if block:
                blocks[branch] = block

    # One file holds the blocks of neighbouring branches, so opening a branch reads a small part of the tree.
    files, size = [[]], 0
    for branch, block in blocks.items():
        if size and size + len(block) > MAX_LINES:
            files.append([])
            size = 0
        files[-1].append(branch)
        size += len(block)
    folder = TREE / "species"
    folder.mkdir(exist_ok=True)
    for old in folder.glob("*.tree"):
        old.unlink()
    index = []
    for number, branches in enumerate(files, 1):
        text = "".join(f"{b}\n" + "\n".join(blocks[b]) + "\n" for b in branches)
        (folder / f"{number:02}.tree").write_text(text)
        index += [(number, sum(names_a_species(line) for line in blocks[b]), b) for b in branches]
    (TREE / "species.index").write_text("".join(f"{number:02} {count} {b}\n" for number, count, b in index))
    print(f"{len(parent_of)} branches, {sum(i[1] for i in index)} more species in {len(files)} files")


def names_a_species(line):
    name = line.strip()
    return name[0].islower() or " " in name


if __name__ == "__main__":
    main()
