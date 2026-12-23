#!/bin/bash
# Package the signed player and an editable source tree. Optional preview
# and contact sheet arguments refer to the same build (see release-0.2.md).
set -euo pipefail
source "$(dirname "$0")/env.sh"
name="${1:-release}"
if [[ ! "$name" =~ ^[A-Za-z0-9][A-Za-z0-9._-]*$ || "$name" == *.app ]]; then
  echo "Use a new release directory name such as v0.2." >&2
  exit 2
fi
out="$ROOT/Builds/$name"
if [[ -e "$out" && ( ! -d "$out" || ! -f "$out/SHA256SUMS" || ! -f "$out/QRIS-macOS.zip" || -L "$out" ) ]]; then
  echo "Existing path is not a QRIS delivery, leaving it in place: $out" >&2
  exit 2
fi
evidence="$ROOT/.work/evidence/$name"
mkdir -p "$evidence"
tmp=$(mktemp -d "$ROOT/.work/archive-check.XXXXXXXX")
trap 'rm -rf "$tmp"' EXIT
stage="$tmp/delivery"
mkdir "$stage"
codesign --verify --deep --strict Builds/QRIS.app
ditto -c -k --sequesterRsrc --keepParent Builds/QRIS.app "$stage/QRIS-macOS.zip"
python3 - "$stage/QRIS-source.zip" <<'PY'
import sys,zipfile,pathlib
# Work the same way in the original checkout and an unpacked source drop.
files=[pathlib.Path(n) for n in ("README.md",".gitignore")]
for root in ("Assets","Packages","ProjectSettings","tools","docs","Native","Music"):
    for p in pathlib.Path(root).rglob("*"):
        if not p.is_file() or p.is_symlink():continue
        if any(n.startswith(".") or n in {"bin","obj","__pycache__"} for n in p.parts):continue
        if p.suffix in {".log",".pyc",".tmp",".user",".pdb",".zip"}:continue
        files.append(p)
with zipfile.ZipFile(sys.argv[1],"w",compression=zipfile.ZIP_DEFLATED,compresslevel=6) as z:
    for p in sorted(files):z.write(p,"QRIS/"+p.as_posix())
with zipfile.ZipFile(sys.argv[1]) as z:
    names=set(z.namelist())
    for entry in ("Assets/Scenes/QRIS.unity","Assets/Resources/ReadingOrder.txt","Native/QRIS.csproj",
                  "Packages/manifest.json","Packages/packages-lock.json","ProjectSettings/ProjectVersion.txt"):
        if "QRIS/"+entry not in names:raise RuntimeError("Missing "+entry)
    for n in names:
        if not n.startswith("QRIS/Assets/") or n.endswith(".meta"):continue
        p=pathlib.PurePosixPath(n)
        while p.as_posix()!="QRIS/Assets":
            if p.as_posix()+".meta" not in names:raise RuntimeError("Missing metadata for "+str(p))
            p=p.parent
    damaged=z.testzip()
    if damaged:raise RuntimeError("Damaged "+damaged)
    print(len(names),"source files verified")
PY
ditto -xk "$stage/QRIS-macOS.zip" "$stage"
codesign --verify --deep --strict --verbose=1 "$stage/QRIS.app"
plutil -extract CFBundleShortVersionString raw "$stage/QRIS.app/Contents/Info.plist"
artifacts=(QRIS-macOS.zip QRIS-source.zip)
if [[ -n "${2:-}" ]]; then
  cp "$2" "$stage/QRIS-preview.mp4"
  artifacts+=(QRIS-preview.mp4)
fi
if [[ -n "${3:-}" ]]; then
  cp "$3" "$stage/QRIS-scenes.jpg"
  artifacts+=(QRIS-scenes.jpg)
fi
(cd "$stage" && shasum -a 256 "${artifacts[@]}" >SHA256SUMS && shasum -a 256 -c SHA256SUMS)
cp .work/evidence/{prepare.log,build.log,unity-build.provenance.json} "$evidence/"
# Keep previous deliveries intact and avoid mixing an old app with a fresh zip.
if [[ -e "$out" ]]; then
  prior=$(mktemp -d "$evidence/previous.XXXXXXXX")
  mv "$out" "$prior/"
fi
mv "$stage" "$out"
ls -lh "$out"
