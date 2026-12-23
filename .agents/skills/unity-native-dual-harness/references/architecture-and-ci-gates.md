# Dual-Runtime Architecture & Release CI Gates

Concrete configuration patterns extracted from `Native/QRIS.csproj`, `tools/host.sh`, `tools/dev.sh`, `tools/font.sh`, `tools/build.sh`, `tools/package.sh`, `Assets/QRIS/Editor/Project.cs`, and `Assets/QRIS/Editor/Validation.cs`.

---

## 1. Dual-Compile `.csproj` Layout

Link Unity's engine-agnostic C# directories directly into the `.NET 8` native project:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <InvariantGlobalization>true</InvariantGlobalization>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <LangVersion>9.0</LangVersion>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="*.cs" />
    <Compile Include="../Assets/QRIS/Core/**/*.cs" LinkBase="Core" />
    <Compile Include="../Assets/QRIS/View/**/*.cs" LinkBase="View" />
    <Compile Include="../Assets/QRIS/Editor/Checks/*.cs" LinkBase="Checks" />
  </ItemGroup>
</Project>
```

### Compiling the Thin Metal Host (`tools/host.sh`)
```bash
clang++ -std=c++17 -fobjc-arc -fvisibility=hidden -fno-exceptions -O2 \
  -mmacosx-version-min=13.0 -arch arm64 -dynamiclib Native/Host.mm \
  -framework Cocoa -framework Metal -framework MetalKit -framework QuartzCore \
  -framework GameController -framework AVFoundation -framework ImageIO \
  -install_name @rpath/libPaper.dylib -o .work/bin/libPaper.dylib
```

Symlink `Assets/Resources/{Paintings,Glyphs.txt,Sounds}` and `Native/Paper.metal` into `.work/Resources/` so native builds share live assets with zero copying.

---

## 2. Stable-UV Incremental CJK Font Atlas (`tools/font.sh`)

When adding or editing dialogue:
1. Collect ASCII `32..126`, all `>= 128` Unicode codepoints from `Assets/QRIS/**/*.cs`, plus explicit UI glyphs.
2. Preserve existing `Assets/Resources/Glyphs.txt` ordering first, then append `sorted(chars - known.keys())` so previously packed glyphs never change atlas coordinates:

```python
known = {}
if layout.is_file():
    for row in layout.read_text().splitlines():
        code = row.partition(' ')[0]
        if code.isdecimal():
            known[int(code)] = None
for i in known:
    print(i)
for i in sorted(chars - known.keys()):
    print(i)
```

3. Pipe codepoints to a FreeType + libpng packer (`tools/font.cpp`) into a temporary staging dir, then atomically move `Glyphs.png` and `Glyphs.txt` into `Assets/Resources/`.

---

## 3. Offscreen Proof Video Pipe

Pipe raw `1600×900` `bgra` frames from the native Metal offscreen renderer directly into `ffmpeg` without intermediate disk frames:

```bash
bash tools/dev.sh --movement | ffmpeg -hide_banner -loglevel error -y \
  -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 \
  -an -vcodec libx264 -pix_fmt yuv420p -preset fast -crf 15 -movflags faststart \
  .work/v2/Study.mp4
```

---

## 4. Batch-Mode Unity Preflight Gate (`Project.Prepare`)

Run before every build (`unity run "$ROOT" --timeout 900 --no-tail --format json -- -executeMethod Qris.Editor.Project.Prepare`):

| Gate | Assertion |
| --- | --- |
| **Scene & Settings** | Linear color space, Retina enabled, app icons assigned, scene registered in `EditorBuildSettings`, title surface texture matches `Art.Title` with `16:9` ratio. |
| **Textures & Alpha** | Every `Art.Names` entry loads with no duplicates, meets minimum dimensions, and preserves alpha channel (`GraphicsFormatUtility.HasAlphaChannel`) whenever the source PNG has alpha. |
| **Shaders** | `Ink` and `Page` shaders load and `!ShaderUtil.ShaderHasError(shader)`. |
| **CJK Glyph Coverage** | `Glyphs.png` is NOT `Alpha8` (must use Red channel); every non-ASCII character inside string literals across `Core/` and `View/` exists in `Glyphs.txt`. |
| **Audio Format** | Every `AudioClip` under `Resources/Sounds/` is `48000 Hz`, `2` channels, `length > 0`, and minimum clip count met. |
| **InputSystem Bindings** | Add virtual `Keyboard`, `Gamepad`, and `Mouse` devices; assert every `InputAction` binding matches an active control path (catching broken arrow/WASD/gamepad mappings). |
| **Multi-Hz Matrix + Prefetch** | Execute `TestRoute` across `{24, 30, 45, 60, 75, 90, 120, 144} Hz` × assist modes + full `NarrativeMatrix()` (`64/64` routes, all captions/letters/endings); auto-write `Assets/Resources/ReadingOrder.txt`. |

---

## 5. Reproducible macOS Build & Source Package Verification

### Build & Codesign (`tools/build.sh`)
```bash
"$CLI" build "$ROOT" --target StandaloneOSX --output "$ROOT/Builds/App.app" \
  --no-tail --timeout 1200 --log-file "$ROOT/.work/evidence/build.log" \
  --provenance-path "$ROOT/.work/evidence/unity-build.provenance.json" --format json
# Keep provenance outside the .app bundle so strict codesign verification succeeds
mv -f Builds/App.app/unity-build.provenance.json .work/evidence/ 2>/dev/null || true
codesign --verify --deep --strict --verbose=2 Builds/App.app
```

### Source Zip Unity `.meta` Completeness Check (`tools/package.sh`)
```python
with zipfile.ZipFile(archive_path) as z:
    names = set(z.namelist())
    for n in names:
        if not n.startswith("QRIS/Assets/") or n.endswith(".meta"):
            continue
        p = pathlib.PurePosixPath(n)
        while p.as_posix() != "QRIS/Assets":
            if p.as_posix() + ".meta" not in names:
                raise RuntimeError(f"Missing metadata for {p}")
            p = p.parent
    if z.testzip():
        raise RuntimeError("Damaged zip entry")
```

### Final Delivery Checks
1. Archive `.app` with `ditto -c -k --sequesterRsrc --keepParent`.
2. Generate `shasum -a 256` into `SHA256SUMS` and verify with `shasum -a 256 -c SHA256SUMS`.
3. Unpack and run `open -n App.app --args -qrisGuest` to verify Metal initialization and clean exit while confirming existing user saves remain byte-identical.
