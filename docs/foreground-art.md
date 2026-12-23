# 风从海上来 · 前景与落脚点

LLQ 落脚的位置由 `Ledge.Top` 决定。地面画稿各自以草沿、木板上沿或砖石踏面为基准。斜坡只改变沿路高度，柱子、垂根与灯穗依然向下。花瓣松开时先抖落碎屑，然后随可站立的时间一起淡去。两个相接的草坡从同一列纹理取色，草根层在原画的实色区交叠。

## 贴住地面的影子

v0.2.2 用两笔由实到虚的颜色贴住承重的鞋底和小狗的爪子。笔触沿坡面走，在断边收淡，到相接的台面上连续延伸。湿站台取蓝灰，木板取暖棕，冰面取浅蓝。双脚离地、游泳、落座以及踩在光路、灯台、叶片、花瓣和薄踏板上时会收起这层投影。

龙华寺的台阶用同一片石板铺到柱脚，门洞前露出踏面，两端将石纹铺进斜角。车站台面、包边和支座共用地面坐标。近景和检查数据见[试玩记录](review-0.2.2.md)。

## 点灯后的路

v0.2.1 里，临港的浪花、苏州河的花枝、罗山路的银杏、京都的折扇和北海的极光都沿着实际踏面展开。两张图集里的六幅画、取样行和章末行车插画见[水彩画稿记录](art-0.2.1.md)。

## v0.2 的三张透明原画

使用内置 imagegen 各自生成，保留原始透明度。三张文件均在 `Assets/Resources/Paintings/`，由 [Canvas.cs](../Assets/QRIS/View/Canvas.cs) 登记，由 [Foundation.cs](../Assets/QRIS/View/Foundation.cs) 按原画上的落脚线取样。

| 原画 | 画面中的用途 |
| --- | --- |
| [InkPetals.png](../Assets/Resources/Paintings/InkPetals.png) | 深浅花瓣和绿叶。触地、下沉和再次出现沿用关卡时序。 |
| [InkSteps.png](../Assets/Resources/Paintings/InkSteps.png) | 石阶取自第 115 和 381 行。站台两侧的四级石阶下方加上支架，原来第 648 行的灯座由新画的折扇与花枝接替。 |
| [InkCoralCourt.png](../Assets/Resources/Paintings/InkCoralCourt.png) | 泉州的红砖廊。以柱心为接缝，在需要高度的位置延续墙身。 |

## 各段画稿

- [标题与沪杭列车](title-art.md) · [苏州河的露台](bund-art.md) · [罗山路的屋顶](luoshan-art.md)
- [泉州的花摊与古厝](min-art.md) · [京都的灯与檐](kyoto-art.md) · [草地与小岛](meadow-art.md) · [冰岸与鲸](ocean-art.md)
- [人物、动物和同行表演](yang-art.md) · [场景和分镜原稿](paintings.md)

下方为本次三张原画使用的完整英文提示词。

## InkPetals.png

Create a production sprite sheet for an original lyrical Chinese watercolor side-view platform game QRIS. Ultra-wide LANDSCAPE canvas about 2:1, genuine clear transparent background. Exactly THREE individual separated floating side elevation props, one centered in EACH of THREE equal horizontal rows, all three roughly 86 percent of canvas WIDTH, equal length and each slender and shallow, hand-painted, elongated. Large transparent gaps. Each object is a single unbroken delicate curved shape as viewed absolutely SIDE-ON. Its narrow brightly lit lip is a strictly LEVEL horizontal straight unbroken line from the far left tip to the far right tip (this line is where a tiny traveler can stand); beneath this line its volume droops gracefully 1/8 of its length like a little suspended crescent boat with upturned tips and sky light along the rim. Top row: a single enormous thin vermilion pink camellia flower petal, rose and coral and tiny white-edged frills, radiating fine translucent red veins. Middle row: a long willow green and deep jade leaf, with hair-fine gold and forest-teal veins, hints of water beads and a curving short stem to the left. Lower row: a pale ivory blush pink magnolia petal with luminous apricot and scarlet veins, deeper wine shadows along bottom, artfully torn edge. Refined poetic Asian sumi-e botanical watercolor on cold press paper, real granulating pigments, glowing transparent edges, ink dry brush accents and gold filigree thin details. Thin, dainty, irregular organically painted silhouettes. Preserve transparency around the objects, all 3 silhouettes fully contained in canvas. Totally empty transparent ground without shadow. No environment, flowers, people, decorations, outlines, type or labels. No grids, no watermarks. No 3D lighting, no vectors, no opaque paper rectangle.

## InkSteps.png

Production prop sheet for QRIS, an original panoramic side-scrolling Chinese watercolor game. Wide horizontal canvas, aspect 2 to 1, TRANSPARENT background. Exactly three different single small HORIZONTAL STONE FOOTBRIDGES seen absolutely in elevation from the side, one above the other, one centered in EACH of three equal height horizontal rows, each object takes 86 percent of canvas width. Room of transparent empty space around every object, no overlaps. The upper edge of each stone has to be a perfectly level, long, thin bright horizontal line for a foot to stand on with no geometry rising above the edge. All three are floating slim elegantly tapered slabs, width about 7 times thickness; a profile resembling the curved slice of the bottom of a gondola or a wing. At each end of the level long golden walking edge, the underside curves down toward the middle in a shallow arc, like half a long wide leaf. Do not draw literal boats. Polished old cut limestone and indigo ink shadows, bright worn gilt trims and tiny stains of moss along one edge, calligraphic dry brush, beautiful poetic delicate real watercolor, lavish translucent granulated pigments on textured paper, fading broken edges below. The top prop is an ancient weathered suspended pale blue slate slab with one carved ocean wave motif and two slender cracks. Middle is a warm tea-stained light limestone slab with very fine carved curling cloud filigree, small ivy fronds hanging along its base. Bottom is a deep plum and faded crimson slender painted wooden support with antique brass detail, an elegant curved eave profile inspired by an antique Kyoto lantern. Absolutely clean air underneath. No supports, objects on top, people, ropes, words, shadows, floor, water, buildings, background colors, lettering or frames. No chunky geometry, no 3D. Strictly transparent, isolated 3 painted beams only.

## InkCoralCourt.png

Create an exquisite architectural illustration for an original watercolor side-scrolling game QRIS. ONE isolated architectural module in perfectly orthographic frontal elevation. Horizontal 2:1 canvas on real transparent background. The subject is a TWO-bay colonnade of a traditional Quanzhou southern Fujian Chinese house made from weathered warm VERMILION RED BRICKS and white granite, designed as the underside of a footpath. Fully symmetrical architecture, two large open archways of IDENTICAL size. The two rounded arches are centered exactly on the two quarter-points. Keep the void inside and behind the arches perfectly transparent. A continuous strictly LEVEL THIN WALKABLE GRANITE COPING STONE ACROSS THE ENTIRE WIDTH exactly at 8-10% of the height of the image. NOTHING ABOVE THIS EDGE. From there, brown/red brick spandrels with intricate scarlet herringbone brick patterns in fine white mortar, faint gray carved limestone rosettes and a small exquisite traditional sea crab blossom in the center. At both edges and in the exact center, THREE VERTICAL UPRIGHT NARROW stone/brick piers with pale granite capitals descend off the bottom of the page. Let the straight, unadorned lowermost vertical brick shafts continue right to the canvas bottom so they can be continued. Use the entire canvas width left to right, no top building, no roof, no foundations or ground. Module can be joined to a neighbor left and right. A sprinkling of loose pink bougainvillea sprigs clinging down from the brickwork, tender jade leaves and a few droplets, very spare. No people, no figures, no shadows, NO LANTERNS, no signage, no characters, no scenery or objects through the arches. Dreamlike sun and mist, graceful hand-traced edges, finely observed Chinese architectural pen and watercolor painting. Diffused soft ochre, silvery sienna, coral madder washes and teal-grey shadows on textured paper. True luminous transparent washes, blossoms in the color, visible paper tooth, irregular edges, fine dry brush accent, exquisite light. Authentic restrained traditional watercolor, airy and poetic. No cartoony shapes, no flat vector, no hard artificial seams, no 3D. Full alpha clear outside and through both arches.

