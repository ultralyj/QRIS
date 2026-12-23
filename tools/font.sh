#!/bin/bash
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
mkdir -p .work/fonts
origin=https://raw.githubusercontent.com/google/fonts/main/ofl/notoserifsc
test -f .work/fonts/serif.ttf || curl -fsSL --retry 3 "$origin/NotoSerifSC%5Bwght%5D.ttf" -o .work/fonts/serif.ttf
test -f docs/OFL-NotoSerifSC.txt || curl -fsSL --retry 3 "$origin/OFL.txt" -o docs/OFL-NotoSerifSC.txt
c++ -std=c++17 -O2 tools/font.cpp $(pkg-config --cflags --libs libpng freetype2) -o .work/bin/font
stage="$(mktemp -d "$ROOT/.work/fonts/atlas.XXXXXXXX")"
trap 'rm -f "$stage/Glyphs.png" "$stage/Glyphs.txt"; rmdir "$stage"' EXIT
python3 - <<'PY' | .work/bin/font .work/fonts/serif.ttf "$stage/Glyphs.png" "$stage/Glyphs.txt"
from pathlib import Path
chars=set(range(32,127))
data=''.join(p.read_text() for p in Path('Assets/QRIS').rglob('*.cs'))
data+='启程继续旅程设置旅册离开退出回到标题回应八十岁那下次去这儿？临港嘉定上海杭州罗山路月日风筝花雨灯火一二三四五六七八九十。·“”「」…—'
chars.update(ord(x) for x in data if 128<=ord(x)<65536)
# Keep the existing UVs stable. Moving an unchanged character to a different
# part of the atlas changes its small-size filtering in the game.
layout=Path('Assets/Resources/Glyphs.txt')
known={}
if layout.is_file():
    for row in layout.read_text().splitlines():
        code=row.partition(' ')[0]
        if code.isdecimal(): known[int(code)]=None
for i in known: print(i)
for i in sorted(chars-known.keys()): print(i)
PY
mv "$stage/Glyphs.png" Assets/Resources/Paintings/Glyphs.png
mv "$stage/Glyphs.txt" Assets/Resources/Glyphs.txt
