#!/bin/bash
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
if [[ ! -f .work/bin/cels || tools/cels.cpp -nt .work/bin/cels ]];then c++ -std=c++17 -O3 tools/cels.cpp -o .work/bin/cels;fi
for name in "$@";do
    f="Assets/Resources/Paintings/$name.png"
    echo "$name"
    size="$(ffprobe -loglevel error -select_streams v:0 -show_entries stream=width,height -of csv=s=' ':p=0 "$f" 2>/dev/null || ffprobe -loglevel error -select_streams v:0 -show_entries stream=width,height -of csv=p=0 "$f"|tr , ' ')"
    ffmpeg -loglevel error -i "$f" -f rawvideo -pix_fmt rgba - | .work/bin/cels $size ${CEL_GRID:-}
done
