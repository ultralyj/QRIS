---
name: unity-native-dual-harness
description: >-
  Architecture and verification workflow for pairing a Unity 2D game with a fast native .NET 8 +
  Metal dual runtime sharing identical Core/View C# code, plus multi-Hz deterministic playthrough
  testing, stable-UV CJK font atlases, offscreen proof rendering, and reproducible macOS build/sign/
  package pipelines (distilled from QRIS). Use when structuring engine-agnostic Unity gameplay,
  accelerating iteration/visual QA via headless native rendering, or building strict preflight and
  packaging gates for macOS Unity releases.
---

# Unity + Native .NET/Metal Dual-Runtime & Deterministic QA Pipeline

Use this workflow to eliminate slow Unity Editor compile/play cycles during heavy art, animation, and gameplay iteration while guaranteeing bit-accurate parity and rock-solid macOS release packaging.

## Core Principles

1. **Strict Core / View / Host separation.** Keep simulation (`Core`), procedural 2D mesh/batch generation (`View`), and test routes (`Checks`) in pure, Unity-free C# (`LangVersion 9.0`). Both Unity (`Assets/QRIS/Unity`) and a thin native `.NET 8 + Metal` host (`Native/`) compile the *exact same source files*.
2. **Sub-second native iteration + offscreen proof.** Use `dotnet build` + a single compiled `libPaper.dylib` (Objective-C++/Metal) to run interactive playtests, capture headless 1600×900 PNGs at exact world coordinates, pipe raw BGRA frames into `ffmpeg` H.264 proof videos, and generate standalone A/B HTML comparison pages.
3. **Deterministic multi-Hz simulation & cross-runtime parity.** Never rely on a single 60 Hz manual playthrough. Replay scripted journeys across `24, 30, 45, 60, 75, 90, 120, 144 Hz` × accessibility modes × collectible routes in *both* `.NET` and `Unity`, asserting identical story flags, SFX timing, and finite mesh/UV bounds.
4. **Automate every asset invariant before build.** Run a headless Unity batch-mode `Prepare` gate that validates textures, alpha channels, shaders, CJK glyph coverage, 48 kHz stereo audio, InputSystem bindings, texture prefetch order, and the full 64-route narrative matrix before invoking `unity build`.

## Workflow Steps

### Step 1: Structure Dual-Compiled C# Layers

Organize the repository so `Native/*.csproj` directly links Unity's pure-C# folders without duplicating code (see [Architecture & CI Gates](./references/architecture-and-ci-gates.md)):

- `Assets/QRIS/Core/` — Fixed-timestep simulation, physics/ledges, narrative flags, camera, versioned binary save/bookmark encoder. Zero `using UnityEngine;`.
- `Assets/QRIS/View/` — Immediate-mode 2D triangle-batch painter emitting `(position, color, uv)` vertices and texture batch descriptors. Zero `using UnityEngine;`.
- `Assets/QRIS/Editor/Checks/` — Headless deterministic input routes, boundary/recovery fuzzers, and narrative matrices compiled by *both* Unity Editor and Native `.NET 8`.
- `Assets/QRIS/Unity/` — Thin Unity runtime shell (`MonoBehaviour`, `RawImage` full-screen target, `InputSystem`, `AudioSource` soundstage, HLSL `Ink.shader` + `Page.shader`).
- `Native/` — Thin `.NET 8` + `Host.mm` (Metal/Cocoa/AVFoundation/GameController) + `Paper.metal` (MSL mirror of `Ink.shader`/`Page.shader`) + specialized proof runners (`RainProof`, `FootfallProof`, `DetailChecks`, etc.).

### Step 2: Maintain Stable-UV CJK Font Atlases & Prefetch Lists

1. **Incremental CJK glyph atlas (`tools/font.sh` + `font.cpp`)**:
   - Scan all `Core/` and `View/` `.cs` files for non-ASCII characters plus explicit UI strings.
   - Read existing `Glyphs.txt` first and emit previously packed codepoints in their exact original order, appending only *new* codepoints at the end.
   - **Why:** Preserves identical UV coordinates for unchanged glyphs so small-size bilinear/trilinear filtering never shifts between builds.
   - Import `Glyphs.png` as `SingleChannel` (Red), never `Alpha8`, and fail build validation if any C# string contains an unpacked glyph.
2. **Playthrough-recorded texture prefetch (`ReadingOrder.txt`)**:
   - During batch-mode `Prepare`, execute a real playthrough route and record the exact order in which textures appear per chapter (`0..9`).
   - Save `ReadingOrder.txt` automatically so runtime code prefetches upcoming paintings in chunks and unloads stale chapter textures without hand-maintained asset lists.

### Step 3: Run Fast Native Visual & Regression Proofs

Before opening Unity or cutting a build, iterate via `bash tools/dev.sh`:

1. **Interactive guest playtest (`--playtest`)**: Uses an in-memory save file so real user saves remain untouched (also ship a `-qrisGuest` CLI flag in the production app).
2. **Targeted scene/animation proofs**: Render exact `(chapter, x, y, flags, frame)` bookmarks to `.work/tests/*.png`, or pipe raw `1600×900` BGRA at `60 fps` straight into `ffmpeg -f rawvideo -pixel_format bgra` to review turn cycles, rain/umbrella clearance, and camera transitions.
3. **Geometry & vertex integrity audits**: Assert zero NaN/Inf vertices, valid batch/index ranges, hand-to-hand contact tolerances, zero dual-character sole overlap, and backward-compatible restoration of legacy save-file samples.
4. **Interactive A/B review pack**: For polish releases, bundle before/after offscreen screenshots + offline-rendered audio comparisons into a single self-contained HTML page (with `V`-key in-place version toggle) for rapid human sign-off.

### Step 4: Execute Unity Preflight, Build, Sign & Package

Follow [Architecture & CI Gates](./references/architecture-and-ci-gates.md) for zero-surprise releases:

1. **Close the Unity Editor** so batch mode has exclusive workspace lock.
2. **Run batch-mode `Prepare`** (`unity run ... -executeMethod Project.Prepare`):
   - Configures `PlayerSettings` (Linear color space, Retina, bundle version, app icons, build scenes).
   - Verifies all registered paintings exist, match size/alpha invariants, shaders compile cleanly, all CJK glyphs are packed, all audio clips are 48 kHz stereo, and every InputSystem binding resolves against virtual Keyboard/Gamepad/Mouse devices.
   - Runs the full multi-Hz narrative matrix (e.g., `8 rates × 2 assist × 2 guide × 2 collection = 64/64` journeys) and regenerates `ReadingOrder.txt`.
3. **Build & verify code signature** (`tools/build.sh`):
   - `unity build --target StandaloneOSX --output Builds/App.app`
   - Move build provenance outside the `.app` bundle before verification so `codesign --verify --deep --strict --verbose=2 Builds/App.app` passes cleanly.
4. **Package & verify integrity** (`tools/package.sh`):
   - Archive `.app` with `ditto -c -k --sequesterRsrc --keepParent` (preserving macOS bundles/signatures).
   - Build a clean source archive excluding `.git`, `.work`, `Library`, `Builds`, `bin`, `obj`, `__pycache__`, and **assert every file and directory under `Assets/` has a matching `.meta` file** plus `zip.testzip() is None`.
   - Generate and verify `SHA256SUMS` across all deliverables, and smoke-test the extracted `.app` in `-qrisGuest` mode while confirming existing user save SHA-256 hashes remain unchanged.

## Verification Checklist

- [ ] `bash tools/dev.sh --edges` and `bash tools/dev.sh --journey matrix` pass 100% natively in seconds.
- [ ] Cross-runtime parity check confirms Unity and `.NET` emit identical narrative flags and SFX frames on the same input tape.
- [ ] `unity run ... -executeMethod Project.Prepare` passes with zero console errors or warnings.
- [ ] Packaged source archive passes `.meta` completeness check and `zip.testzip()`.
- [ ] `codesign --verify --deep --strict` and `shasum -a 256 -c SHA256SUMS` pass on release artifacts.
