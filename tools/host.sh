#!/bin/bash
set -eu
source "$(dirname "$0")/env.sh"
clang++ -std=c++17 -fobjc-arc -fvisibility=hidden -fno-exceptions -O2 -mmacosx-version-min=13.0 -arch arm64 \
  -dynamiclib Native/Host.mm -framework Cocoa -framework Metal -framework MetalKit -framework QuartzCore \
  -framework GameController -framework AVFoundation -framework ImageIO -install_name @rpath/libPaper.dylib \
  -o .work/bin/libPaper.dylib
