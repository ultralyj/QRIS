#!/bin/bash
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
mkdir -p .work/v2
bash tools/dev.sh --movement | ffmpeg -hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 -an -vcodec libx264 -pix_fmt yuv420p -preset fast -crf 15 -movflags faststart .work/v2/Study.mp4
