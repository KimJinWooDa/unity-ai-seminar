"""Check file pairs and top-level GUIDs without launching Unity or writing files."""
import argparse
import os
import re
import stat
import sys
from collections import defaultdict
from pathlib import Path


def ignored(path):
    name = path.name
    return (name.startswith(".") or name.endswith("~")
            or name.lower() in {"cvs", "thumbs.db", "desktop.ini"}
            or name.lower().endswith(".tmp"))


def linked(path):
    # Windows junctions can point outside the project.
    attrs = getattr(path.lstat(), "st_file_attributes", 0)
    return path.is_symlink() or bool(attrs & stat.FILE_ATTRIBUTE_REPARSE_POINT)


def check(root):
    guids = defaultdict(list)
    findings = []
    skipped = []
    count = 0

    def visit(folder):
        nonlocal count
        entries = {p.name: p for p in folder.iterdir()}
        for name, path in sorted(entries.items()):
            if ignored(path):
                continue
            relative = path.relative_to(root).as_posix()
            if linked(path):
                skipped.append(relative)
                continue
            if path.is_dir() or not name.endswith(".meta"):
                meta = entries.get(name + ".meta")
                if meta is None or not meta.is_file():
                    findings.append(f"Missing .meta: {relative}")
                if path.is_dir():
                    visit(path)
                continue

            if not path.is_file():
                raise OSError(f"Not a regular file: {path}")
            if name[:-5] not in entries:
                findings.append(f"Missing asset: {relative}")
            count += 1
            with path.open(encoding="utf-8-sig") as stream:
                ids = [line[5:].strip() for line in stream if line.startswith("guid:")]
            if len(ids) != 1 or not re.fullmatch(r"[0-9a-fA-F]{32}", ids[0]):
                findings.append(f"Invalid GUID field: {relative}")
            else:
                guids[ids[0].lower()].append(relative)

    visit(root)
    for guid, paths in sorted(guids.items()):
        if len(paths) > 1:
            findings.append(f"Duplicate GUID {guid}: {', '.join(paths)}")
    for path in skipped:
        print(f"Skipped link: {path}")
    for problem in findings:
        print(problem)
    print(f"Checked {count} .meta files, {len(findings)} findings, {len(skipped)} skipped links")
    return 1 if findings else 0


def main():
    parser = argparse.ArgumentParser(
        description=__doc__,
        epilog="Skips dotfiles, names ending in ~ or .tmp, CVS, Thumbs.db, "
               "desktop.ini, symlinks and Windows reparse points.",
    )
    parser.add_argument("assets", type=Path, help="Project Assets directory")
    root = parser.parse_args().assets
    try:
        if root.name != "Assets" or not root.is_dir() or linked(root):
            parser.error("Pass the project's Assets directory, not a link or project root.")
        return check(root)
    except (OSError, UnicodeError) as exc:
        print(f"Check incomplete: {exc}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
