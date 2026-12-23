# Sprite Registration, Import Pipeline & Watercolor Shaders

## 1. Automated Cel Measurement Protocol (`cels.cpp` Pattern)

Pipe any generated `4×2` (or `C×R`) sprite sheet as raw RGBA from `ffmpeg` into a C++ scanner to catch invisible defects before importing into the engine:

```bash
size="$(ffprobe -loglevel error -select_streams v:0 -show_entries stream=width,height -of csv=s=' ':p=0 "$f")"
ffmpeg -loglevel error -i "$f" -f rawvideo -pix_fmt rgba - | ./cels $size 4 2
```

### What the Scanner Checks Per Cel
1. **Gutter clearance (`alpha > 32`)**: Computes minimum distance from any faintly painted pixel to the 4 edges of its cell (`min(faint.x, cellW - faint.r, faint.y, cellH - faint.b)`). A value of `0` immediately flags ink bleeding into a neighboring cel.
2. **Opaque silhouette bounds (`alpha >= 151`)**: Tracks `(x, y, r, b)` and `height = b - y + 1` to confirm consistent character height across all 8 frames.
3. **Foot contact band**: Collects pixels within `y > shape.b - 8` to measure stance width and verify grounded soles align across frames.
4. **Anatomical color-band anchors**: Uses normalized vertical coordinate `s = (y - shape.y) / height` plus simple RGB ratios to locate:
   - Head crown (`s < 0.071`)
   - Eye/face centroid (`s < 0.162`, warm skin ratio)
   - Waist/ribbon/strap (`0.285 < s < 0.495`)
   - Torso center (`0.24 < s < 0.426`)
5. **Non-standard gutter handling**: If a wide stride/tail slightly crosses an ideal grid seam, share a custom per-cel horizontal crop bound in the renderer registration table rather than clipping toes or hair tips.

### Multi-Character Contact Verification
When animating paired actions (holding hands, shared umbrella, lifting a kite):
- Store per-cel normalized `(x, y)` coordinates for wrist, palm, sleeve cuff, and soles.
- Render overlapping sleeves/hands cleanly by drawing a localized fingertip sub-rect in front of the partner's sleeve using the same sprite sheet.
- Assert maximum palm-to-palm drift (e.g., `< 1.0` world px) and zero sole-mask overlap across all pose combinations in headless tests.

---

## 2. Unity `AssetPostprocessor` Rules (`InkImport.cs` Pattern)

Enforce deterministic texture settings in code so human import mistakes never wash out colors or strip alpha:

```csharp
var t = (TextureImporter)assetImporter;
t.textureType = TextureImporterType.Default;
t.sRGBTexture = false; // Mix watercolor pigments in display space; convert to Linear in Page shader
t.alphaSource = TextureImporterAlphaSource.FromInput;
t.alphaIsTransparency = !assetPath.EndsWith("/Glyphs.png");
t.npotScale = TextureImporterNPOTScale.None;
t.isReadable = false;
t.mipmapEnabled = true;
t.wrapMode = TextureWrapMode.Clamp;
t.filterMode = FilterMode.Trilinear;
t.maxTextureSize = 4096;
t.textureCompression = TextureImporterCompression.Uncompressed;
```

For single-channel CJK/Latin font atlases (`Glyphs.png`):
- Switch `textureType = TextureImporterType.SingleChannel` and set `singleChannelComponent = TextureImporterSingleChannelComponent.Red`.
- Reject `TextureFormat.Alpha8` in build validation so the shader's `.r` channel lookup always works identically on Unity and Metal.

---

## 3. Single-Pass UV-Encoded Watercolor Shader Architecture

Avoid material switching and draw-call explosions by encoding **ink recipes directly into out-of-range UV coordinates** inside one unified `Ink` shader (mirrored identically in Unity HLSL/CG and Metal MSL):

| `uv.x` Range | Ink Recipe | Behavior |
| --- | --- | --- |
| `> 1.5` | **Glyph / Text** | Samples `_MainTex` at `(uv.x - 2, uv.y).r` as alpha mask |
| `>= -0.1` | **Painted Sprite / Backdrop** | Standard `tint * tex2D(_MainTex, uv)` in display space |
| `< -10` | **Wet Paper Wash** | Multi-octave `_Grain` warp + pigment stain + pale ivory paper reserve blend controlled by `uv.y` |
| `< -7` | **Flat Ink** | Pure vertex color (crisp lines, subtle UI accents) |
| `> -2.5` | **Soft Glow / Particle** | Smooth cubic radial falloff `fall * fall * (fall + 0.22)` |
| `> -4.5` | **Watercolor Plume / Cloud** | Organic grain-distorted radial wash with slightly darker wet rim (`1.03 - 0.18 * smoothstep(...)`) |
| `else` | **Dry-Brush Stroke** | Textured pigment granulation modulating alpha and color value |

### Full-Screen Paper Post-Process (`Page` Shader)
Apply once after compositing the entire scene into a display-space render target:
1. **Waterline reflection**: Below `_Water.w`, warp vertically inverted reflection using scrolling `_Grain` ripples, blend toward water tint with depth, and add bright foam highlights.
2. **Grading & vignette**: Desaturate subtly toward warm paper gray `(.254, .655, .091)` and apply gentle radial exposure vignette.
3. **Fiber-guided bloom & resonance halo**: Advance wet transition fronts (`_Wash`, `_Halo`) along paper-fiber noise (`_Grain`), darkening the wet pigment rim (`1 - edge * 0.044`) where color settles.
4. **Dry paper tooth**: Add subtle screen-space grain (`i.position.xy / 512`).
5. **Single Linear conversion**: Under Unity Linear color space, run `GammaToLinearSpace(saturate(col))` at the very end so Unity matches native sRGB Metal output pixel-for-pixel.
