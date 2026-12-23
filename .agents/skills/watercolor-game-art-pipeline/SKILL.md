---
name: watercolor-game-art-pipeline
description: >-
  End-to-end prompt engineering, transparent sprite-sheet registration, and watercolor shader
  integration workflow for hand-painted 2D indie games (distilled from QRIS). Use when generating
  consistent stylized watercolor/ink backdrops, narrative illustrations, walkable transparent
  platform atlases, modular orthographic architecture, or 4x2 character animation sheets, and
  when validating sprite gutters/contacts or configuring sRGB-to-Linear Unity/Metal watercolor shaders.
---

# Watercolor 2D Game Art Generation & Registration Pipeline

Use this workflow to turn AI image generation into production-grade, animation-ready 2D game assets with cohesive traditional watercolor aesthetics, crisp alpha transparency, sub-pixel gameplay alignment, and zero visual haloing.

## Core Principles

1. **Lock style once, specialize by asset class.** Keep a shared style header (paper stock, pigment granulation, fine graphite contour, negative-space restraint, explicit negative list) and pair it with strict geometric layout constraints tailored to each asset class.
2. **Design prompts for engine geometry, not just beauty.** Every walkable ledge, repeating arch, or character animation cel must declare exact scanline ratios, cell centers, margins, and invisible-prop gaps so runtime code can register feet, hands, and platforms deterministically.
3. **Separate generation from cleanup and hand/pose fixes.** Use a 2–3 pass edit chain (`stylized-concept` → `background-removal` → `precise-object-edit`) instead of fighting a single overloaded prompt.
4. **Never trust visual inspection alone.** Measure alpha gutters, opaque bounding boxes, foot rows, and contact points programmatically with an RGBA pixel scanner before accepting any sprite sheet.
5. **Mix inks in display (sRGB) space, convert once at paper post-process.** Watercolor pigment blending looks washed out in linear light; import paintings with `sRGBTexture = false` and perform `GammaToLinearSpace` once in the full-screen paper pass.

## Workflow Steps

### Step 1: Choose the Asset Class Blueprint

Consult [Prompt Templates & Blueprints](./references/prompt-templates.md) and select the matching template:

| Asset Class | Aspect / Layout | Key Geometric Contract |
| --- | --- | --- |
| **Panoramic Backdrop** | `2.65:1` ultra-wide full bleed | Atmospheric backdrop only; leave bottom quarter quiet/open; **no ground, paths, or characters** |
| **Story Illustration** | `16:9` full bleed | Consistent character bible (back/side silhouettes), quiet dark/blank strip reserved for UI/subtitles |
| **Walkable Platform Atlas** | `2:1` transparent PNG, 3 horizontal rows | Centered at `1/6`, `1/2`, `5/6` height; `86–90%` width; **ruler-straight horizontal walkable top edge** with all painted mass hanging *below* it |
| **Modular Architecture** | `2:1` transparent orthographic frontal elevation | Symmetrical bays (e.g., 2 arches at quarter-points), walkable coping stone at `8–10%` height, straight piers extending to bottom edge for tiling, clear alpha through arches |
| **Character Animation Sheet** | `16:9` transparent PNG, `4 cols × 2 rows` (8 cels) | Cell centers at `12.5%, 37.5%, 62.5%, 87.5%` width; hair top at `4–5%`, soles at `95–96%` cell height; generous transparent gutters; **no cast shadows, ground, or gridlines** |

### Step 2: Run Iterative Multi-Pass Edits for Animation Sheets

When a character holds a runtime-animated prop (umbrella, kite string, companion's hand) or needs dynamic hair/clothes overlaid in code:

1. **Base sheet (`stylized-concept`)**: Generate the 8-cel sheet anchored to an existing reference character sheet to preserve proportions, palette, and brushwork.
2. **Alpha purification (`background-removal`)**: If pale paper halos or gray wash linger around silhouettes or between legs/hair, run a dedicated `background-removal` pass requesting `alpha = 0` everywhere outside the figure with no outer white outline or aura.
3. **Localized anatomical edit (`precise-object-edit`)**: Keep 90% of the sheet frozen and edit only the target region (e.g., removing trailing hair to animate procedural hair locks over a clean shoulder, or shifting fists 40–42 px forward of the chin/chest around an *invisible* vertical umbrella pole).
4. **Companion anti-collision choreography**: For two-character interactions (e.g., walking under one umbrella), paint each character on a separate transparent sheet with complementary foot phase (when A extends, B tucks) and explicit outer-side bag/prop placement so silhouettes never clash.

### Step 3: Quantitative Registration & Gutter Audit

Run an automated RGBA measurement pass (see [Sprite Registration & Shaders](./references/sprite-registration-and-shaders.md)) on every generated sheet:

1. Pipe PNG through `ffmpeg -i sheet.png -f rawvideo -pix_fmt rgba -` into a lightweight scanner (`cels.cpp` pattern).
2. Check **gutter clearance** (`alpha > 32` distance from cell borders) — reject or trim any cel bleeding across a cell divider.
3. Extract per-cel metrics:
   - Opaque silhouette height (`alpha >= 151`) for consistent scale across all 8 cels.
   - Bottom 8-pixel band for exact foot-contact baseline.
   - Color-band centroids for eye-line, ribbon/waist, and torso anchor registration.
4. For walkable platform atlases, record the exact pixel row of the straight top lip (e.g., rows `108`, `384`, `661`) and bind engine collision `Ledge.Top` directly to that scanline.

### Step 4: Configure Engine Import & Watercolor Shaders

Follow [Sprite Registration & Shaders](./references/sprite-registration-and-shaders.md) to wire assets into Unity (or a custom Metal/OpenGL renderer):

1. Enforce import settings via an `AssetPostprocessor`:
   - `sRGBTexture = false` (display-space pigment mixing)
   - `alphaSource = FromInput`, `alphaIsTransparency = true` (except single-channel red glyph atlases)
   - `npotScale = None`, `mipmapEnabled = true`, `filterMode = Trilinear`, `wrapMode = Clamp`, `textureCompression = Uncompressed`
2. Render sprites and procedural strokes in a single batched UV-recipe ink shader (`Ink.shader` / `Paper.metal`) supporting textured paintings, single-channel text glyphs, wet watercolor blooms, and dry-brush pigment granulation.
3. Composite through a full-screen paper post-process (`Page.shader`) that adds water reflection/foam, radial wet-rim bloom transitions along paper fibers, subtle dry-paper grain, and a final `GammaToLinearSpace` conversion.
4. Add grounded visual polish in code rather than baking into sprites:
   - Surface-tinted contact shadows hugging slope normals and fading near ledge drops (hidden while airborne, swimming, or on light/petal steps).
   - Multi-strip horizontal mesh slicing for trees/foliage swaying proportionally to distance from root anchor.

## Verification Checklist

- [ ] Every PNG with transparency passes automated `HasAlphaChannel` check and zero-halo check against both dark indigo and warm ivory backgrounds.
- [ ] Every animation sheet passes `cels` scan: consistent cel heights, non-zero gutter margins, and registered foot/hand/anchor coordinates.
- [ ] Every walkable platform registers its exact top scanline so character soles sit flush on flat and sloped ledges without floating or sinking.
- [ ] All prompts and source references are archived in `docs/` so any single painting can be reproduced or re-edited consistently.
