#!/bin/bash
set -eu -o pipefail
source "$(dirname "$0")/env.sh"
mkdir -p .work/v2 Builds/Studies
bash tools/dev.sh --change | ffmpeg -hide_banner -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 -an -vcodec libx264 -pix_fmt yuv420p -preset fast -crf 16 -movflags faststart .work/v2/change.mp4
ffprobe -v error -select_streams v:0 -show_entries stream=width,height,nb_frames,duration .work/v2/change.mp4
cp .work/v2/change.mp4 Builds/Studies/LLQ-03.mp4
