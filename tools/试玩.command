#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
printf '%s\n' 'QRIS · 风从海上来' '试玩进度只在这次打开时保留。' '按 Tab 打开旅册，选中一章后按两次回车进入。按 E 回看插画。'
exec /bin/bash tools/dev.sh --playtest
