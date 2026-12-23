<div align="center">

# QRIS · Wind From the Sea

**A lyrical, hand-painted watercolor 2D narrative platformer built with Unity + Native .NET 8 / Metal**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Unity](https://img.shields.io/badge/Unity-6000.7.1f1-black?logo=unity)](ProjectSettings/ProjectVersion.txt)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](Native/QRIS.csproj)
[![Platform](https://img.shields.io/badge/macOS-Apple%20Silicon-000000?logo=apple)](#quick-start)
[![Version](https://img.shields.io/badge/Version-v0.2.2-teal)](docs/review-0.2.2.md)

[简体中文](README.md) | **English**

<br />

<img src="Assets/Resources/Paintings/TitleAirLoose.png" alt="QRIS · Wind From the Sea" width="88%" />

</div>

---

## Overview

**QRIS (*Wind From the Sea*)** is a nine-chapter lyrical 2D journey—walking from a dawn seawall in Lingang across Suzhou Creek, the Donghai Sea Bridge, Shanghai apartment rooftops, a monsoon high-speed train between Hangzhou and Shanghai, red-brick courtyards in Quanzhou, lantern-lit Kyoto lanes, an imagined windswept meadow, and finally an aurora coast leading to an eighty-year-old dinner table with three destinations.

There is no death penalty. Alongside eighteen illustrated letters and a 2560 × 1440 photo mode, this repository open-sources the complete, reproducible engineering stack behind the game: **hand-painted watercolor prompt & sprite registration pipelines, code-driven MIDI + hybrid Foley audio mastering, and a dual-runtime Unity + Native .NET 8 / Metal architecture with deterministic 64-route verification.**

### Visual Gallery

| Ch. 1 · Dawn Estuary | Ch. 2 · Suzhou Creek Terraces |
| :---: | :---: |
| ![Estuary](Assets/Resources/Paintings/Estuary.png) | ![Balcony](Assets/Resources/Paintings/Balcony.png) |
| **Ch. 5 · Monsoon Rail** | **Ch. 9 · Aurora Shore** |
| ![Umbrella](Assets/Resources/Paintings/Umbrella.png) | ![Boreal](Assets/Resources/Paintings/Boreal.png) |

---

## Key Highlights

- **Dual-Runtime Shared Core (Unity + Native .NET 8 / Metal)**: Fixed-timestep simulation (`Core`), immediate-mode 2D triangle-batch renderer (`View`), and playthrough test suites (`Checks`) are pure Unity-free C# compiled identically by Unity 6 and a thin native `.NET 8 + Objective-C++/Metal` host (`Native/`). Iterate and render headless 1600 × 900 proofs in seconds without launching the Unity Editor.
- **Display-Space Watercolor Shader Parity**: `Assets/Resources/Ink.shader`, `Page.shader` (HLSL/CG), and `Native/Paper.metal` (MSL) implement matching UV-encoded ink recipes (painted textures, single-channel text, wet blooms, dry brush) mixed in display space, followed by a single full-screen paper post-process (water reflections, fiber-guided wash transitions, paper tooth, and final Linear conversion).
- **153 Watercolor Paintings & Sprite Sheets**: Includes `2.65:1` ultra-wide backdrops, `16:9` storybook keyframes, `2:1` 3-row transparent walkable platform atlases, and `4×2` 8-cel character sheets—verified quantitatively via a C++ RGBA pixel scanner (`tools/cels.cpp`) for gutter clearance, footlines, and dual-character hand/sole registration.
- **Code-Driven Soundtrack & Hybrid Foley Pipeline**: 11 original chapters composed in Python (`Music/Score.py`), rendered via `FluidSynth` + harmonic air strings + 3-band diffused convolution hall + seamless musical-boundary loop tail folding (`Music/Render.py`), and gated by automated EBU R128 loudness audits (`-14.7 LUFS`, `-1.8 dBTP`, `48 kHz` stereo via `Music/Audit.py`). 13 surface-aware L/R footsteps are synthesized from one lossless dry recording (`Music/FlatSoles.flac`) with polyphase pitch-resampling and modal floor resonances (`Music/Foley.py`).
- **Stable-UV Incremental CJK Font Atlas**: `tools/font.sh` + `tools/font.cpp` scans all C# strings and appends newly introduced Noto Serif SC glyphs without shifting existing atlas UVs.
- **64/64 Multi-Hz Deterministic Verification**: Both Unity and Native `.NET` replay the entire nine-chapter journey across `24, 30, 45, 60, 75, 90, 120, 144 Hz` × normal/assist × zero/all-18 letters, checking 37 story captions, 3 endings, legacy save compatibility, and InputSystem bindings.
- **Reusable Open-Source Agent Skills**: Distilled into 3 modular skills under [`.agents/skills/`](.agents/skills/) ready for any Agent Skills-compatible coding assistant.

---

## Nine Chapters & Palette

| Chapter | Setting | Ink Tone | Dynamic Accent Pigments |
| --- | --- | --- | --- |
| 1 · Tide | Lingang dawn seawall & distant skyline | Indigo | Mist blue, soft apricot |
| 2 · Resonance | One Thousand Trees terrace over Suzhou Creek | Dusk violet | Coral red |
| 3 · Wind Rises | Longhua Temple & Donghai offshore wind turbines | Aubergine | Vermilion, burnt ochre |
| 4 · Dwelling | Luoshan Road spring rooftops & apartment window | Forest green | Ginkgo gold |
| 5 · Two Cities | Monsoon Shanghai–Hangzhou railway | Prussian black | Teal, warm gold under umbrella |
| 6 · Blossoms | Quanzhou red-brick courtyards & floral hairpins | Carmine plum | Crimson, blush pink |
| 7 · Lanterns | Hanamikoji summer night in Kyoto | Indigo violet | Warm amber |
| 8 · Swallow Kite | Imagined coastal meadow & playful puppy | Pine teal | Lime, turquoise |
| 9 · Another Sea | Northern aurora & the 80-year-old dinner table | Ultramarine | Emerald, ice blue |

---

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move, swim, navigate menus | Arrow keys / `WASD` | Left stick / D-pad |
| Confirm, resonate with golden light | `Enter` / `E` | `A` confirm, `X` resonate |
| Jump, glide, petal-step | `Space` (hold to glide, mid-air tap to petal-step) | `A` |
| Open umbrella | Hold `S` or `Shift` | `B` / Right trigger |
| Call paper swallow guide | `E` | `X` |
| Read letter / open journal | `Tab` | `Y` |
| Photo Mode (`2560 × 1440` PNG) | `Q` (`Space` zoom, `E`/`Enter` saves to `~/Pictures/QRIS/`) | Right stick press |
| Pause / Back | `Esc` | Menu / `B` |
| Return to last safe ledge | `R` | View / Select |
| Fullscreen / Mute | `F` / `M` | — |

- **Accessibility**: Pause menu provides **Assist ("Lightness")** mode for forgiving jumps/glides/umbrella and **Calm** mode to reduce dynamic camera and motion sway.
- **Saves & Guest Mode**: Saves live at `~/Library/Application Support/Swallow Letters/QRIS/journey.dat` (with `.prev` backup). Pass `--args -qrisGuest` to the macOS app to play from the beginning in memory without touching existing saves.

---

## Quick Start

### Prerequisites

| Workflow | Requirements |
| --- | --- |
| **Unity Editor** | Unity `6000.7.1f1` (URP + MacStandaloneSupport) |
| **Native .NET + Metal Playtest (no Unity)** | macOS 13+ (Apple Silicon), Xcode Command Line Tools, `.NET 8 SDK` |
| **Optional Audio / Font / Trailer Pipelines** | Python 3 (`numpy`, `scipy`, `soundfile`, `mido`), `fluidsynth`, `ffmpeg` / `ffprobe`, `freetype2`, `libpng` |

### Option A: Open in Unity

```bash
git clone https://github.com/ultralyj/QRIS.git
cd QRIS
```
Open the repository root in **Unity 6000.7.1f1**, load `Assets/Scenes/QRIS.unity`, and press **Play** (Editor uses an isolated `studio.dat` save).

### Option B: Native .NET 8 + Metal Instant Playtest (Apple Silicon)

```bash
bash tools/dev.sh --playtest
# Or double-click tools/试玩.command in Finder
```

Press `Tab` on the title screen to open the chapter journal; guest progress stays in memory only.

---

## Verification, Asset Pipelines & Packaging

```bash
# 1. Fast native regression & offscreen visual proofs
bash tools/dev.sh --edges            # Edge cases, rapid turns, swimming, rail & save recovery
bash tools/dev.sh --journey matrix   # 64/64 multi-Hz deterministic playthrough matrix
bash tools/dev.sh --screens          # UI & journal screen checks
bash tools/dev.sh --footsteps        # Surface-aware footstep event regression
bash tools/dev.sh --title rain       # Shared-umbrella gait & hand-contact audit
bash tools/dev.sh --title rail       # Station, boarding & wheel-rail alignment audit

# 2. Sprite-sheet registration & incremental CJK font atlas
bash tools/cels.sh InkRainWalk InkYangShelter
bash tools/font.sh

# 3. Reproducible music & Foley regeneration + EBU R128 loudness QA
python3 Music/Score.py
python3 Music/Render.py
python3 Music/Audit.py
python3 -c 'import sys; sys.path.insert(0, "Music"); import Foley; Foley.footfalls()'

# 4. Headless Unity preflight, signed macOS build & verified packaging (close Editor first)
bash tools/build.sh
bash tools/package.sh v0.2.2
```

---

## Reusable Agent Skills

The complete art, audio, and dual-runtime engineering techniques from QRIS are packaged as three reusable Agent Skills under [`.agents/skills/`](.agents/skills/):

| Skill | Focus | Entry |
| --- | --- | --- |
| **`watercolor-game-art-pipeline`** | Watercolor prompt blueprints (2.65:1 backdrops, 16:9 keyframes, 3-row walkable atlases, 4×2 character sheets), multi-pass cleanup, C++ cel measurement, and sRGB-to-Linear shaders | [`SKILL.md`](.agents/skills/watercolor-game-art-pipeline/SKILL.md) |
| **`procedural-game-audio-pipeline`** | Python/MIDI scoring, FluidSynth + harmonic air strings + 3-band convolution hall, seamless loop folding, hybrid single-source multi-surface footsteps, and EBU R128 CI audits | [`SKILL.md`](.agents/skills/procedural-game-audio-pipeline/SKILL.md) |
| **`unity-native-dual-harness`** | Shared Core/View Unity + Native .NET 8 / Metal architecture, stable-UV CJK font atlases, 64/64 multi-Hz regression matrices, offscreen proof pipes, and macOS build/sign/package gates | [`SKILL.md`](.agents/skills/unity-native-dual-harness/SKILL.md) |

---

## Repository Layout

```text
QRIS/
├── Assets/QRIS/Core/           # Engine-agnostic deterministic simulation, terrain, narrative & saves
├── Assets/QRIS/View/           # Engine-agnostic 2D triangle-batch painter & procedural animation
├── Assets/QRIS/Unity/          # Thin Unity runtime host (PaperRenderer, Soundstage, TravelerInput)
├── Assets/QRIS/Editor/         # Batch-mode preflight (Project.cs), AssetPostprocessor & Checks
├── Assets/Resources/           # 153 watercolor PNGs, 55 stereo 48kHz audio files, shaders & glyphs
├── Native/                     # .NET 8 + Objective-C++/Metal native host & offscreen proof runners
├── Music/                      # Score.py, Render.py, Foley.py, Audit.py, Preview.py, MIDI & cues.json
├── tools/                      # build.sh, package.sh, dev.sh, font.sh, cels.sh, preview.sh
├── docs/                       # Direction, story, full painting prompt archives & release reviews
└── .agents/skills/             # 3 modular open-source Agent Skills
```

---

## License & Third-Party Notices

- Source code and documentation are released under the [MIT License](LICENSE).
- Typography uses **Noto Serif SC** under the SIL Open Font License 1.1 ([`OFL-NotoSerifSC.txt`](Assets/StreamingAssets/Notices/OFL-NotoSerifSC.txt)).
- Soundtrack rendering uses **MuseScore General Lite SoundFont** under MIT / CC0 / Public Domain terms ([`MuseScore-General-Lite.txt`](Assets/StreamingAssets/Notices/MuseScore-General-Lite.txt)).
