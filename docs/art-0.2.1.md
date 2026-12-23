# 风从海上来 · 东海大桥与点灯后的路

v0.2.1 新增三张透明水彩画。下方保留用内置 imagegen 生成各图时的英文提示词。文件在 `Assets/Resources/Paintings/`，均为 1774 × 887 PNG。

[返回试玩记录](review-0.2.1.md) · [查看本机画面对照](../.work/v021/对照.html)

[Platforms.cs](../Assets/QRIS/View/Platforms.cs) 用实际平台坐标、宽度和坡度注册踏面。[Native/DetailChecks.cs](../Native/DetailChecks.cs) 核对 18 段落脚线，检查了平台初次可用、移动、斜坡和 2.25 倍相机近景。

## 车窗里的两个人

第三章沿用步行时的海面、风机和桥跨。[Interlude.cs](../Assets/QRIS/View/Interlude.cs) 把车轮与桥面接在同一条线上，两只轮毂按车身相对路面的行程转动。普通模式里，近桥、远处风机和夕阳依次慢下来。平稳模式保留静帧。

[InkEastbound.png](../Assets/Resources/Paintings/InkEastbound.png)

![车窗里的两个人](../Assets/Resources/Paintings/InkEastbound.png)

<details>
<summary>展开原始提示词</summary>

Use case: stylized-concept. One isolated transparent production sprite, a tender Chinese ink-and-watercolor illustration for an original side scrolling game, QRIS. Show one small modern pearly ivory hatchback car driving toward the RIGHT, perfectly side-on orthographic elevation from the passenger side. Wide horizontal composition. Both deep indigo wheels are equally sized perfect circles, fully visible with lightly painted antique silver hub centers, on exactly the same bottom baseline, a level car. Warm orange sunset illuminates roof, glass and hood from the right; car body in warm creamy yellow-white and reflected thin scarlet, honey, indigo and muted plum shadows. Elegant understated modern compact five door everyday car, no branding. Through the SINGLE front side window two young adult Chinese lovers side by side in the front row, finely sketched and small, clear warm silhouettes. The closer passenger in a soft golden yellow top with round glasses and long loose deep ink hair trailing to the left, looking out toward the sea; the slightly further driver with short dark hair and glasses wearing a charcoal jacket, looking ahead to the right, hands on the wheel. Both seated at the same depth along the car, heads above the window sill. Rear window just reflects the sunset. Fine hand drawn warm graphite and wet ink contours, gently bleeding sunset pigment washes, cold press paper texture inside the forms, warm glints. Lyrical picture-book art. Clean recognizable silhouette with real transparent alpha around the ENTIRE vehicle. Entire car fills 90% of the image width with clear margin on all sides. Nothing else. No ground, road, cast shadow, reflection underneath, water, sky, white paper background, signs or letters. No type, numbers, labels, speed lines or badge. Not a technical drawing, vector icon or photorealistic render.

</details>

## 沿踏面展开的光

三幅画分别取浪花、金粉花瓣和极光。横跨临港的水面、苏州河露台、罗山路的斜坡与冰岸上空。三行亮边分别取自原图第 108、384 和 661 行，光会沿着坡度铺开。完整画面出现后平台才可落脚。

[InkLightPaths.png](../Assets/Resources/Paintings/InkLightPaths.png)

![沿踏面展开的光](../Assets/Resources/Paintings/InkLightPaths.png)

<details>
<summary>展开原始提示词</summary>

Use case: stylized-concept. Original Chinese watercolor game production atlas with REAL TRANSPARENT background. Wide 2:1 landscape composition. Exactly THREE distinct, very long very shallow suspended brushstrokes of glowing pigment, arranged as three equally spaced horizontal rows, centered at 1/6, 1/2 and 5/6 height. Each stroke fills 90 percent of the canvas width and only 20 percent of the canvas height. Wide empty clear gaps between the three strokes. These are walkable, seen exactly in side elevation. Each has a strictly LEVEL, almost ruler straight warm ivory and antique gold upper edge spanning its full width. All of the expressive shapes hang BELOW its bright thin upper line. The two ends are fine and pointed. Deepest at the middle like a gently weighted silk scarf. Paper-thin, graceful silhouettes, a few small droplets of floating gold beneath. The first upper strip is formed by swirling translucent ocean spray in smoky indigo ink and celadon teal, a curling ivory wave beneath the straight waterline with airy negative spaces like a white feather, subtle flecks of luminous foam. The second middle strip is made of a windblown trail of overlapping delicate autumn gingko leaves in pale gold, ripe persimmon, dusty rose and warm plum, threads of luminous gold filigree following the undersides. The last bottom strip is a veil of northern lights, vivid jade green to turquoise to pale lavender flowing into one another beneath the silver-white edge, with stars and deep azul at the bottom. Weightless, dreamlike and full of light; granulating mineral watercolors, gestural dry brush, negative space and extremely delicate fine traditional ink lines. No scenery or background paper outside the paint, no text, characters, borders, frames or grid, ground or shadows. No rectilinear blocks, no buildings, no ropes, no vertical supports, no vector graphic look, no 3D. Keep all three designs separately isolated, with margins and transparent pixels on all sides.

</details>

## 托起灯笼的折扇

金色银杏、粉白花枝、朱红折扇分别从第 103、387 和 652 行取踏面。罗山路与苏州河的移动台面沿用原路线。京都的纸灯沿用原画，灯在花枝或折扇下摆动。

[InkWindSteps.png](../Assets/Resources/Paintings/InkWindSteps.png)

![托起灯笼的折扇](../Assets/Resources/Paintings/InkWindSteps.png)

<details>
<summary>展开原始提示词</summary>

Use case: stylized-concept. Create one original hand-painted production sprite sheet for an intimate side-scrolling Chinese watercolor game. REAL transparent background, wide 2:1 landscape canvas. THREE distinct long shallow designs, each a little magical floating step where someone could land, strictly side-on 2D. Stack them neatly one above another, in three equally spaced horizontal rows. Center each one at 1/6, 1/2 and 5/6 height. All three fill about 87 percent of the width. Each design is at least SEVEN times wider than tall and has airy space all around. Each has a very fine polished bright ivory-gold line perfectly horizontal across the entire TOP as a walking edge with all of its painting hanging BELOW this level edge. Little star points nestled here and there at the corners. Each tapers to fine tips at the ends. First, top: a bed of autumn ginkgo, several especially beautiful freshly painted luminous golden fan leaves with vermilion stems and curling warm golden wind ribbons, a few bronze rose leaves and tiny copper acorns. Large curling translucent leaves blowing out sideways. Second, middle: the glow of spring peach blossoms, a tiny twisting cinnamon-colored branch with clusters of transparent rosy apricot and cherry pink blossoms and white flower petals delicately tucked beneath the light. A few tender green leaves and pollen. Third, bottom: for a summer night in Kyoto, a very shallow folded vermilion Japanese paper fan decorated with rich burgundy, burnt persimmon, antique gold and pale pink flowers, gold-foil cloud wisps and a few gold fan ribs. A little gold clasp at bottom center for attaching a lantern later. No lantern in the image. Delicate traditional pen and transparent mineral watercolor washes, granulation, precise highlights, airy luminous detail. No people, no text, no symbols, no buildings, no trunks, no water, no backgrounds, no backdrops, no shadows, no borders, no lines joining the separate items, no strings or mechanisms, no frame or grid. Do not overlap the three, do not touch edges. Use the whole canvas width to show the craftsmanship of each very long floating ornament.

</details>
