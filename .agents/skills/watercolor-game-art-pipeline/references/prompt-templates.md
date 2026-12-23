# Prompt Templates & Asset Blueprints

Distilled from QRIS's 153 watercolor paintings and sprite sheets. Replace bracketed placeholders `[...]` while keeping the structural geometry clauses intact.

---

## 1. Shared Style Header & Negative Constraints

Reuse this foundation across all asset classes so backdrops, cutscenes, props, and characters share identical pigment physics:

```text
Authentic translucent traditional watercolor on creamy textured cold-press ivory cotton paper,
visible pigment granulation, wet-on-wet blooms, delicate drying tide marks, soft unpainted paper
reserves, and ultra-fine flowing graphite / ink contours. Contemporary poetic European
picture-book meets East Asian sumi-e ink painting. Restrained, luminous, asymmetrical editorial
shape language with generous negative space.

STRICT NEGATIVES: No text, no words, no letters, no numbers, no signs, no logos, no watermarks,
no borders, no frames, no UI, no gridlines. No 3D lighting, no photorealism, no vector flat
graphics, no thick cartoon outlines, no anime shading, no digital concept-art gloss, no kitsch.
```

---

## 2. Ultra-Wide Panoramic Environment Backdrop (`2.65:1`)

Use for multi-layer parallax skies and far horizons.

```text
Use case: stylized-concept. Original panoramic environment art for a lyrical hand-drawn 2D
platform game. ULTRA WIDE HORIZONTAL landscape 2.65:1 panorama, full bleed. Camera looks straight
horizontally across the scene, an architectural frieze of faraway layers.

COMPOSITION CONTRACT: Only the atmospheric backdrop; NO foreground, NO ground, NO pathways,
NO characters. Leave the bottom quarter particularly quiet, open and light so foreground ink
platforms read cleanly over it. Keep upper center spacious and airy.

SCENE & PALETTE: [Time of day, location, distant landmarks along the lower third, sky/celestial
accents, 4-5 restrained mineral watercolor pigments].

[Insert Shared Style Header & Negative Constraints]
```

---

## 3. Narrative 16:9 Keyframe Illustration

Use for title screens, chapter interludes, and endings. Lock character appearance verbatim across every illustration.

```text
Use case: illustration-story. Original poetic picture-book art for a lyrical 2D game. Wide 16:9
landscape, full bleed on creamy fibrous cold-press paper.

CHARACTER BIBLE (keep verbatim across all illustrations):
- Character A: [Age, build, hair color/length/motion, signature tiny accessory, silhouette outfit].
- Character B: [Relative height, hair, signature outfit/prop].
We see them mainly from behind or minimal side profile, faces understated and intimate.

STAGING & UI RESERVE: [Foreground/midground placement by screen thirds, e.g., right third; exact
subject scale < 1/3 frame height]. Leave [left half blank warm paper for title / bottom strip
quiet dark indigo wash for subtitles].

[Insert Shared Style Header & Negative Constraints]
```

---

## 4. 3-Row Walkable Transparent Platform Atlas (`2:1`)

Packing three horizontal platforms per `2:1` transparent sheet keeps scale and lighting consistent while minimizing texture binds.

```text
Use case: stylized-concept. Production sprite sheet for a side-scrolling watercolor platform game.
Wide 2:1 landscape canvas, GENUINE CLEAR TRANSPARENT background (alpha 0 everywhere outside art).

LAYOUT CONTRACT: Exactly THREE individual separated floating side-elevation props, neatly stacked
one centered in EACH of three equal horizontal rows (vertical centers at 1/6, 1/2, 5/6 height).
Each prop spans ~86-90% of canvas width and ~18-20% of canvas height, with wide empty transparent
gaps between rows and clear margins on all four sides. No overlaps.

WALKABLE EDGE CONTRACT: Strictly orthographic side-on 2D elevation. The upper edge of EVERY prop
must be a strictly LEVEL, ruler-straight, thin brightly lit horizontal line spanning tip to tip
(where a traveler's feet stand). NOTHING rises above this edge. All expressive painted volume
(drooping petals, carved stone underside, hanging vines, glow droplets) hangs BELOW this top line.

ROW 1 (top): [Material, motif, palette]
ROW 2 (middle): [Material, motif, palette]
ROW 3 (bottom): [Material, motif, palette]

NO ground, no supports, no ropes, no cast shadows, no opaque paper rectangle, no gridlines.
[Insert Shared Style Header & Negative Constraints]
```

---

## 5. Modular Repeatable Orthographic Architecture (`2:1`)

Use for bridges, colonnades, brick arcades, and platform undersides that tile seamlessly horizontally or extend downward.

```text
Use case: stylized-concept. Isolated architectural module in perfectly orthographic frontal
elevation on a 2:1 horizontal canvas with REAL TRANSPARENT alpha.

SEAMLESS TILING CONTRACT: Symmetrical two-bay colonnade with two identical open arches centered
at the 25% and 75% width quarter-points. Keep the voids INSIDE and BEHIND both arches 100%
transparent alpha 0. Place a continuous strictly LEVEL thin walkable coping stone across the
ENTIRE width at 8-10% from the top; NOTHING rises above this line. Three vertical narrow piers
(left edge, exact center, right edge) descend straight and unadorned all the way to the bottom
edge so wall shafts can be vertically extended in code. Spans full canvas width left-to-right so
adjacent modules join cleanly on pier centers.

MATERIAL & ACCENTS: [Brick/stone texture, subtle mortar patterns, sparse foliage accents].
NO roof, no ground, no shadows, no lanterns/props blocking arch voids, no scenery through arches.
[Insert Shared Style Header & Negative Constraints]
```

---

## 6. 4×2 8-Cel Character Animation Sheet (`16:9` Transparent)

Use for walking, running, turning, swimming, and paired actions. Always attach the canonical character reference sheet when editing/extending animations.

```text
Use case: stylized-concept. Precise hand-painted 2D character animation sheet in landscape 16:9,
genuine clear PNG alpha. Edit/match our supplied reference character sheet to preserve identical
proportions, costume, brushwork, and watercolor palette.

GRID & REGISTRATION CONTRACT:
- Exactly 8 separate full-body cels in an invisible 4-column × 2-row grid.
- Horizontal cell centers at 12.5%, 37.5%, 62.5%, 87.5% of canvas width.
- Every figure stands wholly inside its own cell with empty transparent margins on all sides:
  top of hair near 4-5% of cell height, lowest sole near 95-96% of cell height.
- Consistent character scale, line weight, and lighting across all 8 cels.
- NO shadows, no ground, no rain, no props unless specified, no white halo/matte, no gridlines.

ACTION CHOREOGRAPHY (reading order, left-to-right):
- Facing / motion vector: [e.g., walking RIGHT; or torso turned slightly while looking LEFT].
- Invisible prop clearance (if applicable): [e.g., fists aligned on an invisible vertical pole
  40 px in front of nose/chest; DO NOT draw the actual umbrella/pole].
- Row 1 (Cels 1–4): [Exact 4 gait/pose phases, e.g., L heel contact; L flat / R lift; R passing; R swing].
- Row 2 (Cels 5–8): [Exact 4 complementary phases, e.g., R heel contact; R flat / L lift; L passing; L swing].

[Insert Shared Style Header & Negative Constraints]
```

---

## 7. Multi-Pass Repair Prompts

### Pass A: Alpha Halo Removal (`background-removal`)
```text
Use case: background-removal. Edit this watercolor sprite sheet preserving all 8 painted figures
in place as closely as possible. Completely remove pale gray halos, paper wash, and semi-opaque
haze behind all figures—including under shoes and fine gaps between legs, arms, ribbons, and hair.
Background must be pure alpha 0 with NO white outline, aura, glow, shadow, or colored spill.
Keep identical 4×2 16:9 layout, poses, scale, and watercolor brushwork.
```

### Pass B: Localized Edit (`precise-object-edit`)
```text
Use case: precise-object-edit. Keep the reference sheet's exact 16:9 layout, registration, face,
costume, and lower-body poses unchanged. Redraw ONLY [specific region, e.g., both forearms and
hands / back hair length] so that [exact pixel/anatomical requirement, e.g., clear gap between
chin and upper fist, upper fist 42 px right of chin, lower fist 40 px in front of chest; or
hair ends cleanly at nape revealing shoulder for procedural hair animation]. Preserve genuine
transparent alpha and original watercolor texture.
```
