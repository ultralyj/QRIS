# 同行与风筝

这一组画围绕两人共享的动作展开。LYJ 先在目的地等 LLQ，看到她时抬手，随后迎上去。两人身高分别约为 118 和 108 个世界单位。手臂、衣褶、五官、发丝和手里的物件都画在同一张全身分镜上。光、热气与丝线随后沿画中的接触点绘制。

## 分镜

| 场景 | 动作与接触点 |
| --- | --- |
| 在路上 | 行走和跑步各有 16 个相位。两步之间插入单独绘制的过渡姿势。脚底、肩带和眼睛分别用于检查落脚、重心和比例。等候时有呼吸、眨眼、表盘反光与招手。 |
| 第二、三章 | LLQ 踮脚，LYJ 弯腰，两人靠近。下一次合影前，他们从侧面对望转向镜头，在快门声响起时稍向彼此倾斜。 |
| 第四章 | 罗山路的餐桌中心在出口右侧 67 个单位。两把椅子和人物分居桌心两侧各 95 个单位。地面固定在 y = 573。两人错开举碗，吊灯轻摆，窗外列车经过，麻雀从窗台起身。铜壶和火锅各自冒出热气。 |
| 第五、六章 | 雨中同行时，LYJ 回头看向 LLQ，一手与她相握，一手从下方托住小臂。两人共用转身进度，跑动与站定各有[八格原画](art-0.2.2.md)。泉州的三次簪花依次添上米白、珊瑚红与蜜黄的花，转身、跳跃和读档时仍贴合发际。 |
| 第七章 | LYJ 先屈膝，再打开戒盒。LLQ 看向下方，捂嘴，随后弯身伸手。高光跟随戒盒。 |
| 第八章 | 小狗把红燕子的尾带当成玩具，听到呼唤就松爪跑来。LLQ 可以原地蹲下拿线轴，也能接着移动。持线分镜涵盖拾取、举手、16 格跑步、转身、跳跃和滑翔。每格都标出绕线处。第二次呼唤时小狗扑进蒲公英，绒毛沿着风口往上飘。 |
| 第八章终点 | 小狗分别从草穗、雏菊、黄花和麦芒后出入。两段空隙内没有可见的跨坡位移。LYJ 留在原来的等候点，目送 LLQ 跑过后转身，逐渐追到她身后。 |
| 第九章 | 松树按远近和树形分层。营地里有望远镜、帐篷、背包、地图和热茶。LYJ 取出保温瓶、拧开杯盖，弯腰靠近 LLQ，最后一起沿着她的指尖望向极光。 |

## 实现

- `Assets/QRIS/View/YangArt.cs` 注册原画并记录整身画稿的脚底坐标。四列两行的人物分镜使用 418 × 470.5 的格内坐标，纹理采样按整图的归一化位置计算。
- `YangMotion.cs` 驱动男主和小狗。最后两幅步态之间的透明间隔偏离标准网格，画面边界由两幅姿态共享，保留整只鞋和爪尖。
- `YangMoments.cs` 编排结尾节奏。`YangMoment` 接管对应章节的 LLQ、阴影与手部物件，其他章节保留主角已有动作。
- `YangApartment.cs`、`YangNorth.cs` 负责厨房和露营地。餐椅、灯罩、桌子、茶杯和帐篷各有独立的脚点或悬挂点。
- `YangSwallow.cs` 同时给人物和红线提供线轴坐标。`YangMeadow.cs` 根据人物位置和剧情进度计算小狗在各段草坡上的坐标。放飞进度读取既有交互状态，不向存档添加新字段。

## 离屏复测

`Native/YangProof.cs` 和 `Native/YangTrail.cs` 使用独立的测试旅册。开发工作区的命令如下，输出写到 `.work/lyj/`。原生播放器也可直接使用 `QRIS --lyj` 和同名参数。

```sh
bash tools/dev.sh --lyj
bash tools/dev.sh --lyj motion
bash tools/dev.sh --lyj follow
bash tools/dev.sh --lyj reel
bash tools/dev.sh --lyj trail
bash tools/dev.sh --lyj stages
bash tools/dev.sh --lyj scan
bash tools/dev.sh --lyj journey
bash tools/dev.sh --lyj journey guide
```

默认命令输出六组双人配合的分镜。独立双人校样里保留人物、手持物和阴影，完整桌椅见 `stages` 的 `scene3.png`。其余模式分别检查以下内容。

| 模式 | 检查内容 |
| --- | --- |
| `motion` | 两种步态、小狗的起伏与收腿。 |
| `follow` | 八格招手和转向，以及从出口前 167 个单位开始的十幅追赶画面。 |
| `reel` | 持线抬手、蹲下拾取、跑步及双向折返。用红线核对每格绕线位置。 |
| `trail` | 草地的压线、松爪、放飞、穿过风口与两段追赶，以及冰面和营地。 |
| `stages` | 第二至第九章结尾的放大镜头。 |
| `scan` | 扫描 8 章共 2072 个时刻的角色顶点和画布栈。另测小狗的完整路径和六种呼唤方式，共 1876 个可见时刻，连续可见帧最大位移为 9.53 个世界单位。双向 16 个跑姿的线轴相邻位置最大差为 1.12 个世界单位。 |
| `journey` | 从第八章起点开始，只输入左右、跳跃与呼唤，通过完整的 `Passage.Step` 更新人物、相机、风口和剧情。途中有松键、快速折返和两次呼唤小狗。在第 2507 帧完成章节，全程零复位。画面见 `live-*.png`。 |
| `journey guide` | 用同样按键走完第八章，保留互动提示、台词和操作指引。第二次呼唤前后见 `guide-wait.png`、`guide-pounce.png`、`guide-seeds.png`。 |
| `blocking` | 重新输出两张只用于绘制走路、跑步过渡分镜的姿态参考。游戏内不绘制这些参考标记。 |

## 原画和生成记录

本组 33 个 PNG 均通过内置 `image_gen` 生成，保留原始透明通道。人物比例和设色以项目内的 `InkRun`、`InkRest`、`InkTurn`、`InkBreeze` 与既有角色稿为准，场景色彩参照项目的晚餐、草地和极光插画。步态过渡使用本地绘制的姿态参考。私人照片未发送给图像生成工具。

下方按文件保留实际提示词。每个文件的标题是相对仓库根目录的保存路径。相同段落只写一次，将各段编号按给出的顺序替换为对应原文，每段之间用一个换行连接。

<details>
<summary>共用段落</summary>

#### P1

```text
This is a precise hand-painted 2D game animation sheet in landscape 16:9, real PNG alpha. Paint exactly eight separate single-character full-body cels in an invisible 4-column by 2-row grid. For each row, centers at 12.5%, 37.5%, 62.5%, 87.5% of width. Give each cell breathing room with empty transparent margins on all sides, clearing hair, shoes and belongings within its own cell. Consistent protagonist, line weight, scale and lighting for every cel. Absolutely empty transparency, NO glow, NO outer white outline, NO cast shadow or ground, NO text or labels, NO border or grid marks, NO background. Richly pigmented silhouettes and subtle delicate watercolor granulation inside each silhouette, clean feather-light brown ink contour and tiny warm ochre highlights on the sun-facing edges.
```

#### P2

```text
Our original protagonist is exactly the young adult East Asian man LYJ in the first reference, with the same soft black hair, gentle eyes, warm soft expression, tall slender boyish figure about 7.4 heads tall and painterly shading. Precisely preserve his loose indigo navy short sleeve t-shirt, drapey dark charcoal long trousers over white low-top sneakers, silver wristwatch on near-side wrist, cream-white small canvas crossbody satchel hanging at his back hip on a slim diagonal ivory strap. Draw a true sequence of animation, eight separate paintings of ONE IDENTICAL CHARACTER. Preserve his identity and clothing over every frame.
```

#### P3

```text
Paint our original heroine LLQ, the EXACT beautiful young adult East Asian woman in reference one, in the exact style of traditional translucent watercolor on cotton paper. Keep her small face, fine round golden wireframe glasses and loose long softly waving dark brown-black hair blowing behind her LEFT toward her waist, never knotted, never tied. Paint the same saffron ochre blouse with airy voluminous bishop sleeves and gathered wrists, a narrow red sash with two trailing red ribbons at waist, a flowing pleated ivory mid-calf skirt, bare ankles, vermilion red flat shoes. Slender natural adult proportions about 7.2 heads tall, precise anatomy, visible warm soft skin, delicate features. Preserve her exact face and clothing in all eight full-body poses. Place her feet close together on same baseline at 92% per cell and leave transparent headroom above the hair. Keep all eight figures safely separated. Faces in SIDE PROFILE RIGHT in every frame. No additional character or prop.
```

#### P4

```text
Paint our original heroine LLQ, the EXACT beautiful young adult East Asian woman in reference one, in the exact style of traditional translucent watercolor on cotton paper. Keep her small face, fine round golden wireframe glasses and loose long softly waving dark brown-black hair blowing behind her LEFT toward her waist, never knotted, never tied. Paint the same saffron ochre blouse with airy voluminous bishop sleeves and gathered wrists, a narrow red sash with two trailing red ribbons at waist, a flowing pleated ivory mid-calf skirt, bare ankles, vermilion red flat shoes. Slender natural adult proportions about 7.2 heads tall, precise anatomy, visible warm soft skin, delicate features. Preserve her exact face and clothing in all eight full-body poses. Place her feet close together on same baseline at 92% per cell and leave transparent headroom above the hair. Keep all eight figures safely separated. Faces in SIDE PROFILE RIGHT in every frame. No additional character.
```

#### P5

```text
Hand-painted prop atlas for our original poetic 2D side-scrolling journey game. Exquisitely delicate traditional watercolor on textured paper, controlled translucent washes with visible pigment pooling and fine sepia or indigo linework as in our reference landscape paintings. Rich pigment, weathered edges. True PNG alpha transparent background. Every item fully visible within its own cell, all grounded horizontal lines level, leave clear fully transparent gutters between entire silhouettes. No composition background or paper rectangle, NO labels, NO grid lines, NO decorative stars or extras, no flat vector art. No people, no animals. No painted glow outside the shapes, no cast shadow.
```

#### P6

```text
Paint our original heroine LLQ, the EXACT beautiful young adult East Asian woman in reference one, in the exact style of traditional translucent watercolor on cotton paper. Keep her small face, fine round golden wireframe glasses and loose long softly waving dark brown-black hair blowing behind her LEFT toward her waist, never knotted, never tied. Paint the same saffron ochre blouse with airy voluminous bishop sleeves and gathered wrists, a narrow red sash with two trailing red ribbons at waist, a flowing pleated ivory mid-calf skirt, bare ankles, vermilion red flat shoes. Slender natural adult proportions about 7.2 heads tall, precise anatomy, visible warm soft skin, delicate features. Preserve her exact face and clothing in all eight full-body poses. Place her feet close together on same baseline at 92% per cell and leave transparent headroom above the hair. Keep all eight figures safely separated. No additional characters, just LLQ.
```

#### P7

```text
Our original protagonist is exactly the young adult East Asian man LYJ in the second reference, with the same soft black hair, gentle eyes, warm soft expression, tall slender boyish figure about 7.4 heads tall and painterly shading. Precisely preserve his loose indigo navy short sleeve t-shirt, drapey dark charcoal long trousers over white low-top sneakers, silver wristwatch on near-side wrist, cream-white small canvas crossbody satchel hanging at his back hip on a slim diagonal ivory strap. Draw a true sequence of animation, eight separate paintings of ONE IDENTICAL CHARACTER. Preserve his identity and clothing over every frame.
```

#### P8

```text
Original art for our game QRIS. Illustrated in the exquisitely restrained hand-painted watercolor and fine sepia ink style of our two reference illustrations. Softly translucent layers of midnight indigo, burnt sienna, honey ochre, candlelight gold on textured cotton paper, pigment pooling, crisp tiny brush strokes, intimate human scale, a few lost-and-found rough watercolor edges. Not pixel art, not 3d. Strictly orthographic side-on view as though looking through a theatrical proscenium. NO people, NO signs or writing, NO logo, NO room labels, NO frame around image. True clean alpha transparent PNG with a few percent clear margins on all sides and no colored background plate. NO cast shadow, horizon line or ground outside the illustrated asset.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangBetween.png</code></summary>

```text
[[P1]]
[[P7]]
PRIORITY ONE: Follow the FIRST reference image as a strict identical skeletal pose chart for all eight of the new drawings. Position each shoulder, elbow, wrist, hip, knee, shoe and heel EXACTLY as marked on the pose chart, at the same angle. Do not adopt its graphical style! The white and flat-color board is only for precise pose and framing, NEVER for style. Repaint every frame from scratch as exquisite authentic traditional watercolor artwork in EXACTLY the rich artistic quality, gentle lighting and costume detail of the SECOND reference. Same young man, no extra props. In-between phases of a rapid running cycle. He runs towards the RIGHT, torso leaning forward, a delighted smile, satchel flying a bit behind him. In BOTH ROWS the first cel has one supporting leg with its shin nearly vertical and other heel raised behind; the SECOND cel demonstrates a high passing bent knee in front of him with the foot passing close behind the opposite knee; the third cel has the front shin still bent and the rear leg just extending, and in the fourth he is about to land. Keep the exact poses of the skeletal model. Keep each hairstyle, wristwatch and ivory satchel consistent. No flat cartoons, no stick limbs, no cutouts, no background, no visual guide lines. Transparent canvas.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangBow.png</code></summary>

```text
[[P1]]
[[P2]]
FULL STANDING PROFILE toward the RIGHT, gradually bending just a little closer to give the forehead of someone unseen a tender kiss. Keep both feet stationary, only a gentle forward BOW OF HIS HEAD AND SHOULDERS, relaxed long arms DOWN at all times, as if to meet someone's hand low in front of his thigh. Do not raise his hands above his hips ever, his elbows almost straight and wrists down. His feet stay firmly on the ground at 91% in all frames, standing with legs close together. The second reference is for emphasis on keeping his hands very low and opening below the waist, standing and bowing gently with his chin directed DOWN, as in that painting. Do NOT draw the woman or the scenery from reference two, he is alone. 
TOP ROW 1. Standing upright, slight smile, arms relaxed. 2. Slight 4 degree nod and arms coming just a little forward. 3. Waist leans forward 7 degrees, head tipping down, fingertips reaching forward but still low by thighs. 4. He leans forward 10 degrees, eyes start to close, head bows gently, long relaxed arm hanging straight down to just in front of his thigh with palm slightly open as if to meet a lover's unseen hand.
BOTTOM ROW: 5. He leans a little further over toward right, face tipped down, dark lashes closed, fingertips extending down toward an invisible sweetheart. 6. A tender smile, eyes closed, leans forward just 16 degrees, lips gently pursed, chin down to meet a shorter lover's forehead. 7. He bows a little further, a lean of 20 degrees, lips tilted DOWN, gives a gentle kiss to the invisible forehead, both hands low below belt level as throughout. 8. The kiss held, eyes softly closed, both hands low. Keep figure slender, tall, standing, same scale as the solo man in reference one. Do not add anything else.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangCamp.png</code></summary>

```text
[[P5]]
A SQUARE prop sheet divided by an invisible 2x2 grid, FOUR distinct small painted camping arrangements for two by the Arctic sea in a clear blue winter twilight, each centered in its own quadrant at 25% and 75% of width and height. All four images in the same consistent light with midnight indigo and deep ocean blue shadows, silvery-green reflections from the aurora above, luminous tiny amber highlights. Match the cinematic impression of the reference art. The illustrations are only for the props described.
UPPER LEFT: A single entire Nordic expedition canvas tent with a muted dark indigo teal flysheet, cream and ochre inner fabric, three-quarter view and a triangular entrance facing toward the LEFT slightly. Warm honey light inside the entrance, two small sleeping bags inside, finely painted guy ropes, folds and a touch of fresh powdery snow carefully on top. No terrain underneath except a very thin blue watercolor dusting of snow around the ground seam. 
UPPER RIGHT: A single beautiful compact black and brass travel camera mounted on a slender three-legged fully extended tripod standing on its three delicate feet. Point its lens a little UP and to the LEFT, ready for a northern lights photograph, tiny mint green and purple glints on the glass. Entire tripod feet visible.
LOWER LEFT: One low rectangular wooden folding camping table, four short splayed wooden legs, on top a single small glowing antique copper camping lantern with glass shade, a folded pale map with a hand-drawn little star in pencil, a small white bowl and a pencil. No thermos flask, no backpack. Lamp shines only inside its glass. A little blue snow resting on the wooden tabletop. Show entire table and legs.
LOWER RIGHT: One small bundled arrangement of a well-worn midnight blue hiking backpack with rolled ochre-yellow and white checkered wool blanket draped over it, red scarf and a few bronze buckles on the side, a little travel notebook tucked in pocket. Blush of green reflected sky light. No thermos. 
Ensure each prop has a delicate warm amber edge catching the lantern light. Do NOT draw snow, ocean, sky, or anything else outside their individual contours. Transparent canvas.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangDining.png</code></summary>

```text
[[P8]]
A game prop sheet in a SQUARE true transparent image split into an invisible TWO by TWO grid. Exactly FOUR separate isolated original watercolor props, one fully contained in each quadrant, centers at 25% and 75% of width and height. Wide, completely transparent gutters between them. They are designed for the same young couple's apartment dinner as in the first reference. Include each prop in full, NO room or backdrop, no floating particles, absolutely no additional drawings. Composition:
UPPER LEFT. One original slender wooden spindle-back dining chair in honey chestnut wood. Side-on facing RIGHT, gently curved backward backrest on the LEFT, seat level halfway up chair, delicate bent wooden supports like in reference, flat seat, four slim tapering legs, no cushion, miniature hand-painted woodgrain. Entire chair, no table, warm right edge light. 
UPPER RIGHT. A single complete small eating arrangement seen from front at table height, slightly above rim. A round bronze Chinese winter lamb hotpot on a compact lit blue-black portable burner, with two tiny amber flame apertures. Inside pot visible red broth with flecks of green scallion, chunks of lamb on bone and bright chili oil, delicious. One little plate of blanched greens and one small plate of dumplings, one on each side of the pot. Items form one long compact low still life, pottery on same invisible horizontal baseline. No steam (steam will be added separately), no chopsticks floating above food, NO actual table or tabletop. 
LOWER LEFT. A single EMPTY simple low narrow rectangular chestnut wood dining table, width approximately three times its height. Strictly straight on, thin sturdy tabletop, warm amber wood, two slim square tapering legs near the left end and two near right, fine grooves, very simple beautifully crafted curved corners, a single white embroidered small linen with subtle pale blue motif hanging over right of middle edge as in first painting. Table entirely bare. Absolutely NOTHING else on it. No chairs.
LOWER RIGHT. A single exquisite hanging amber milk glass pendant shade, softly illuminated pale yellow light, curved ribbed scalloped petal edges, small brass fitting, the exact design and watercolor feel of the single hanging lamp over the couple in first reference. Seen from straight on slightly below. No wire or cord, just the lampshade with its brass cap. No light or glow painted outside its contour.
Only FOUR objects as listed in separate quadrants. A true alpha image, clean edges, no shadows.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangFlat.png</code></summary>

```text
[[P8]]
A single beautiful long horizontal cutaway painting for a 2D side-scrolling game, showing the warmed interior of our young couple's rented Shanghai apartment at Luoshan Road in one continuous room, front wall removed. The actual room is about 3.2 times as wide as it is tall, centered horizontally in a landscape 16:9 transparent image, like an illustrated theater set. Draw ALL outer edges of the room in full. STRAIGHT horizontal level bottom edge, frontal orthographic elevation, NO isometric perspective, no view from above. Transparent air all around the room, no exterior building extending down. The top and outer sides dissolve into soft, uneven dry watercolor paper wisps with rich blue-grey granulation, indigo-painted narrow ceiling beam above, and just a fine umber horizontal skirting board on the bottom edge.
At the LEFT end of this room, the balcony and sitting room. A big fine black-painted metal casement window, a breeze lifting sheer cream curtains, looking out onto the moon and twilight Shanghai skyline, the oriental pearl and an elevated metro bridge with tiny window lights glowing against atmospheric blue haze, reminiscent of first painting. On the sill, a little terracotta pot of rosemary. Framed by rich green trailing vine. Below the window and fully to the LEFT is a small cosy muted moss-green sofa with two ivory cushions, a golden throw, one open book. 
MIDDLE HALF: This is the open area where the game's actors and furniture will later move. Very important: leave the whole central 40% of the room EMPTY from the floor to well above head height, with a warm neutral diffuse golden wall and rich soft illuminated center the color of apricot parchment. The central ceiling is BARE, do NOT draw a pendant lamp. Small tasteful pinned paintings high on wall just to left and right of the center, soft pools of warm light, do NOT add characters, furniture or objects in the empty middle. Absolutely NO table, NO chairs, NO long counter across the middle.
At the RIGHT end of the room, a compact lived-in kitchenette, softly lit honey oak cabinets, ceramic tile splashback with blue botanical pattern, dark bronze faucet, open shelves with porcelain dishes, bottles and small cookbooks, a single round copper kettle on the stove, a bowl of green onions, a vase of white peonies, a little crumpled tea towel. A cream refrigerator at the far right with two tiny taped postcards on it. No island. All kitchen details only in rightmost quarter. 
Paint a whole intimate moment of home, soft ether and hand-drawn finesse, generous clear space, keep each detail sized realistically for an apartment with 2.8m ceiling. All furniture meets the SINGLE horizontal baseline. The painted architecture is the ONLY thing on this true alpha canvas.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangGreeting.png</code></summary>

```text
[[P1]]
[[P2]]
REDRAW THIS SAME 4x2 immaculate animation sheet nearly unchanged, correcting only inconsistent waving arm. Use frame 5 in the lower left of reference for consistency. In EVERY frame the visible NEAR arm with WATCH stays perfectly vertical and relaxed with the hand touching his thigh, silver watch at his hip, overlapping the white strap of his bag exactly like that lower left pose. The OTHER arm, his far arm disappearing behind his torso, is the one that waves. Top row all four cells MUST show the same STILL RELAXED VERTICAL FRONT ARM, watch at belt and relaxed hand by thigh, exactly like lower left pose. His other hand starts invisible, then comes forward from behind on the viewer's right of him, with no watch on the waving hand. Top row 1. profile right, near arm straight down at thigh, far arm hidden. 2. same but far hand just peeking out at waist on the right of his shirt. 3. same but far hand extended 10 inches to the right at waist, palm open. 4. same but far hand lifts to just below chin level. BOTTOM row preserve ALL poses exactly how they are now. NO text NO numbers NO dividing lines, preserve empty alpha around each. A single gentle greeting, no other objects or people.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangLianFlowers.png</code></summary>

```text
[[P1]]
[[P3]]
All eight poses show her wearing a beautiful garland of small pink, orange and creamy white flowers and little green leaves nested into her LOOSE long waves high across the back and side of her head just above her ear, inspired by the last reference of Quanzhou flower pinning. No bun, do not tie up hair, keep her long hair flowing loose down her back exactly as the first reference. No umbrella, no other figures, nothing in her hands. A quiet intimate side-profile sequence, turning away from the rain beneath her unseen companion's umbrella as she tenderly checks the flowers in her hair. She faces screen RIGHT throughout with a soft smile. SAME standing figure and shoes at exactly the same height in every cell. 
TOP ROW: 1. Upright, gazing right and a little up with a delighted smile, arms relaxed low at sides. 2. Tilts her chin down, forearm rises toward chest. 3. Raises one hand near her cheek with the elbow lifted, fingers open. 4. Her fingers lightly graze the blossom just above the visible ear as she checks that it is still there, eyes softly closing. 
BOTTOM ROW: 5. Holds the little flowers tenderly, eyes closed, slight smile of relief, tilting her head a little toward the viewer. 6. Smiles up toward the right, one hand dropping to the soft hair by her shoulder. 7. She lowers that hand to chest level, gaze lifting up at someone unseen, blushing with joy. 8. Relaxes both arms again into same pose as the very first picture, looking up and smiling. No accessories except the flower crown and glasses.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangLianReply.png</code></summary>

```text
[[P1]]
[[P3]]
A warm, emotional response to someone offering a ring. The other person is completely invisible, located to her RIGHT and below her. Draw only LLQ, in perfect RIGHT profile as in the reference, reacting with surprise and tears of happiness, raising both hands to her heart and lower lip and then accepting with her left hand extended forward AND DOWN toward someone kneeling. No props at all. Arms must reach to the RIGHT, never left. Maintain her loose dark hair, airy sleeves, red ribbon, fine wire-rim glasses. Same planted shoes and leg position, without stepping. 
TOP ROW, left to right: 1. Standing, hands at her sides, looks forward. 2. Chin tilted down slightly toward the right, eyes widening as she sees him kneel, hands float up toward waist. 3. Hands at her heart, surprised, gazing down-right. 4. Both hands lightly covering her mouth, eyes shining with happy tears looking down-right, shoulders rise.
BOTTOM ROW: 5. Closes her eyes, one hand near lips and one over her heart, smiling and nodding a small yes. 6. Eyes open, smile, bends a little forward over her hips and starts to extend her delicate left hand forward. 7. She leans further forward, her left forearm extending out to the RIGHT at her waist height, palm down, her right hand touching her heart. 8. She leans forward tenderly toward the right by 18 degrees at her waist, her left hand extends fully outward, slightly down from her waist, palm facing down, relaxed delicate fingers as if to accept a ring. Her right hand is still at her heart. Soft smiling eyes looking down right. Draw ONLY her. No other figure, no ring or box, no hearts, no effects.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangLianSky.png</code></summary>

```text
[[P1]]
Paint our original heroine LLQ, the EXACT beautiful young adult East Asian woman in reference one, in the exact style of traditional translucent watercolor on cotton paper. Keep her small face, fine round golden wireframe glasses and loose long softly waving dark brown-black hair blowing behind her LEFT toward her waist, never knotted, never tied. Paint the same saffron ochre blouse with airy voluminous bishop sleeves and gathered wrists, a narrow red sash with two trailing red ribbons at waist, a flowing pleated ivory mid-calf skirt, bare ankles, vermilion red flat shoes. Slender natural adult proportions about 7.2 heads tall, precise anatomy, visible warm soft skin, delicate features. Preserve her exact face and clothing in all eight full-body poses. Place her feet close together on same baseline at 92% per cell and leave transparent headroom above the hair. Keep all eight figures safely separated. In the TOP row turns to the viewer for a traveler snapshot, in the BOTTOM row faces RIGHT in side profile. No additional character or prop.
TOP ROW of four: Gracefully turns to the viewer for a photo. 1. As first reference, in profile looking to the right with a sweet smile. 2. Turns her head and shoulders toward viewer in a gentle three-quarter view, both eyes visible, hair lifting lightly behind to the left. 3. Full frontal standing with shoulders level, BOTH red shoes planted gently together, loose dark hair flying to viewer's LEFT and both arms relaxed down. 4. Still entirely front-facing and standing in same spot, head tilts tenderly toward viewer's RIGHT, warm bright smile, fine gold rim spectacles glinting a little. No gesturing, just her radiant face. 
BOTTOM ROW four in perfect RIGHT profile: 5. Standing looking up to the upper right slightly above the horizon, open expression. 6. A flash of excitement, she starts to raise one arm toward sky, delicate finger extended. 7. Lifts her chin high, points with one forefinger to something HIGH in the sky ahead and above her on the upper RIGHT, arm 45 degrees above horizontal. 8. Poses with hand up, finger pointing way up toward UPPER RIGHT, head tilted back, delighted. Keep pointing finger inside the cell. Keep all head heights similar in all pictures. Light cool jade reflection in the dark hair in lower row. No camera, no stars or other decoration.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangLianSupper.png</code></summary>

```text
[[P1]]
[[P3]]
Paint an eight-frame animation of LLQ lowering herself to sit down and then warming herself with a bowl of soup at home. The additional animation sheet of the man shows ONLY the poses she should take; draw only the young woman LLQ instead of him, facing the same direction as he is, this is the reverse shot. There is NO table, no chair, no bench, no background. The chair is only implied by the poses. The poses of sitting have a lower eyeline, leave clear space above the hair for all seated drawings. Top row: 1. Standing, bends a little forward about to sit down, relaxed hands at her sides. 2. Bends both knees, hips lowering, arms coming a little forward. 3. Almost seated in profile, knees reaching right angles, forearms reaching forward over the invisible table to receive a small porcelain bowl. 4. Seated comfortably on the invisible stool, thighs horizontal to the RIGHT, feet flat on ground beneath her knees facing right. Her skirt drapes softly over the knees. She raises a small white porcelain bowl with a fine vermilion trim and delicious red soup from waist level, cupped in both hands.
Bottom row: EXACTLY THE SAME seated position in all four, no furniture visible, legs and feet do not move at all. 5. Smiling softly at her unseen companion to the RIGHT, holds bowl of hot red soup with both hands cupped around it at low chest height. 6. She lifts the bowl closer to her face, looking down, lips tucked in as she blows on it. 7. She raises it to her mouth. 8. With her eyes gently closed and a happy smile, she takes a sip from the rim. Hands gracefully holding bowl, all fingers clear. No chair. No visible mist, glow, aura or floor.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangLianTouch.png</code></summary>

```text
[[P1]]
[[P3]]
A tender embrace without ever showing the second person. Animate the subtle transition of LLQ leaning in for a forehead touch with her unseen slightly taller partner standing to her RIGHT and just off screen. Show only LLQ, in strict RIGHT profile throughout. Eight distinct full figures on the same baseline. Keep the body proportions, clothing and pose extremely faithful to the first reference, with organic variation in loose hair, ribbons, folds and expression. 
TOP ROW: 1. Upright as reference looking right, smiling. 2. Turns chin up a little, reaches one relaxed hand forward slightly at hip height with open fingers as if to meet a lover's hand. 3. She shifts her weight to balls of her feet, leans her shoulders forward 4 degrees, eyes closing, hand just a little in front of her thigh, the other hand still relaxed low behind her. 4. Both heels off the ground slightly, rising to tiptoes, weight forward by 6 degrees, eyes closed, forehead reaching to the right, small gentle smile, hands hanging low with fingers a little lifted.
BOTTOM ROW: 5. On tiptoe, leans forward at waist by 9 degrees, outstretched forehead to the right, eyes closed, smiling, one relaxed hand extended LOW forward at hip level, the other at rest. 6. On tiptoe leans a little further forward, 12 degrees, head held high, forehead reaching out toward someone she adores. Keeps her hands low. 7. A deeper 15 degree lean on tiptoes, eyes softly closed, forehead forward, chin tilted a little up, lips delicately pursed. 8. Same deep lean, smile returns, eyes closed blissfully, forehead forward, long dark wavy hair and skirt fluttering softly to the left. Keep the hands low and relaxed. No other person. No extra effect, no decoration, no text.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangListen.png</code></summary>

```text
[[P1]]
Paint our SAME warm russet and cream young Shiba Inu dog from reference one. Same fluffy curled tail, lively dark almond eyes, pointed ears, cinnamon back and white tummy, no clothing, no collar. Exact watercolor texture as reference one. The second reference shows the desired line weight and layout of this small dog, but this sheet is specifically a sit-to-stand transition. Each full dog faces RIGHT, keep the same scale throughout, paws on a horizontal level at 81% down the cell. Keep exactly the same head size and torso size throughout. From left to right in each row. 
TOP ROW four poses of SITTING comfortably on the ground like the upper left one in the first reference. Keep two front paws still. 1. Sits happily looking slightly up right, mouth closed. 2. Same, looks higher up right, right ear perked, gently tilts head. 3. Joyful seated puppy, panting with open mouth and little pink tongue, fluffy tail swaying and ears pricked. 4. Puppy leans her head forward still sitting, looks attentively toward the right at head level. 
BOTTOM ROW four stages of GETTING UP and bouncing into action. 5. Begins to raise her haunches, bringing her head gradually lower, almost rising off her haunches. 6. Standing up now on all four paws in profile, head facing right, tail curled over her back. 7. Leans forward eagerly and drops her shoulders in a play bow, forepaws a little further forward, fluffy tail up, hind legs standing. 8. Full eager play bow, front legs stretched out low, head at paw height, ears back slightly, tongue hanging out, hindquarters up in the air, tail wagging. No collar, no landscape, no strokes outside the dog, no shadow.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangOffer.png</code></summary>

```text
[[P1]]
[[P2]]
Full sequence of getting down on one knee for a marriage proposal. SECOND image is reference for the warm color, emotional tone, and the tiny red ring box only. Keep the final result a transparent animation sheet. EXACT same protagonist in perfect side profile, facing RIGHT every frame with a nervous smile. All soles fit entirely within each cell, leaving clean transparent margins. ALL poses on the same baseline 91% down each cell, his head should be progressively lower in each pose, and leave more empty space at the top above his hair as he goes down on ONE knee. 
TOP ROW, left to right: 1. Standing, reaches into the white satchel with one hand. 2. Takes a tiny CLOSED deep red velvet ring box from the satchel in one hand; steps forward slightly with the far foot. 3. Bends his knees starting to go down on his NEAR knee, rear heel begins to lift, cradles closed red box in hands in front of waist. 4. Mid descent into the proposal kneel, front foot still firmly planted flat in front of him, near knee hovering one hand above invisible floor. 
BOTTOM ROW ALL FOUR solidly kneeling on ONE knee: the NEAR KNEE on the ground, folded leg trailing behind him to the left, his other knee bent ninety degrees in front of him, foot flat to the right. Upright torso. 5. Knee touches down, looking up with nervous sweet smile, two hands cradling closed red box just above lifted knee. 6. Still kneeling, looking at ring box, one hand gently lifting lid, tiny box only half-open. 7. Looks up again at his unseen beloved, raised hands reach forward with tiny crimson box now OPEN revealing a single small gold ring. 8. Still kneeling, smile broadens as he extends the open box toward RIGHT, resting on his upturned two palms at chest height, the cushion cream and ring glinting. Keep box small enough to fit on one palm. No other character, no background, no flowers, no decorative symbols or sparkles.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangPines.png</code></summary>

```text
[[P5]]
A single wide landscape 16:9 PNG cutout tree atlas, exactly FOUR different standalone Arctic pine and spruce silhouettes forming ONE row in FOUR equal-width columns. Centers at 12.5%, 37.5%, 62.5%, 87.5% horizontally. Each tree rises to about 83% of the image height with ample air at top, base aligned at 92% of image height, keep a wide safe transparent air gap between all trees. Each tree distinct and complete down to its trunk and lowest boughs. No overlap. Painted for the snow shore in the foreground of these original Nordic night paintings. Deep midnight indigo silhouettes vibrating with viridian blue and cool slate, serene translucent forest-green details on the tips. A little real-looking soft snow gathers in irregular broken pads along the upper edges of boughs, luminous cold pale teal highlights from overhead aurora. Atmospheric, rich and organic irregular natural shapes. Not ornamental Christmas trees.
From left to right: 1. A single majestic tall narrow dark blue fir, slightly stooping top to the left, tiers of airy delicate branches laden with powdery snow. 2. A single slender windswept pine, more exposed charcoal-brown curving trunk, gracefully irregular long branches reaching mostly right as if wind blew from the sea, only a little snow. 3. A dense dark forest-green spruce with a high, very thin spire and drooping snow-heavy boughs near the bottom, silvery underside. 4. A single upright slender old pine with a partially bare lower trunk, asymmetrical sparse intricate branches tilted up against the sky, jade-lit left-hand tips, small snow-dusted branches near its base. Four different trees, no horizon, no landscape, no starry sky, no floating particles, no ground plane except a very small brush of blue snow at the base of each individual trunk. Leave complete transparency all around.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangPup.png</code></summary>

```text
[[P1]]
One small, happy fox-red and ivory Shiba Inu dog in side profile facing RIGHT, in the style and exact design of the accompanying painting. Pointed ears, bright amber-orange russet soft coat, cream socks, white ruff and curled fluffy cream-tipped tail. An expressive lifelike puppy galloping in the meadow, mouth open and a small pink tongue. Eight DISTINCT frames of one anatomically convincing gallop cycle, evenly spaced poses, each a complete independent watercolor illustration of the same dog. No other subjects. Dog's body stays horizontally oriented, no bounding diagonally up or down. Maintain identical body size for every cel, including the more compact poses, about the width of half of one cell for just the torso between the shoulders and hip. Row one: 1. Forelegs extended reaching forward just about to land, hind legs back. 2. One forefoot contacting the ground ahead, other foreleg bent, rear feet just swinging forward. 3. Both forepaws touching down below the chest, head dips, hind feet tucked. 4. Gathered stretch with both back feet swinging under belly forward, elbows bent, front paws lifting. Row two: 5. Both hind feet land directly under belly, forepaws suspended curled, shoulders rise. 6. Hind legs pushing back to launch, front legs opening forward. 7. Suspension midair with hind legs extending, ears sweeping back. 8. Fully stretched flying pose with front paws straight out in front and rear legs reaching behind. Every single one has the same curly wagging tail. Keep every whole illustration inside the assigned cell, ample padding.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangRain.png</code></summary>

```text
[[P1]]
[[P2]]
Draw the young man facing toward the RIGHT in profile opening and lifting a very broad scarlet red Chinese oiled paper umbrella, wooden shaft and fine warm thin bamboo ribs. The second illustration reference is ONLY for watercolor and design of this elegant scarlet umbrella. Show only the man and his own red umbrella, no other figures, no scenery, no petals. The canopy is very broad and shallow to shelter two people, at least as wide as he is tall. CRITICAL: keep each man SMALL and within his own cell. His height must be only 58% of the cell height in every drawing. Put white soles at 92% of the cell, head at 34%. Always leave wide transparent space above for the canopy. Draw every single umbrella in FULL all the way to both tips, absolutely no overlap or touching any edge. Center the canopy within the cell, the young man slightly to its left. The long wooden pole and the handle are held firmly in front of his chest. Same long shirt and bag as the reference.
Top row: 1. He rests a closed, tightly folded red umbrella upright in one hand, with point aimed up. 2. He grips it with both hands, raising it a little higher, the folds beginning to fan out. 3. He pushes the runner up, narrow cone of pleated scarlet silk about one third open. 4. The pleated umbrella is half open. 
Bottom row: 5. The canopy now rises to three quarters open. 6. The umbrella is FULLY OPEN, low across the top, a broad shallow dome with visible overlapping watercolor bamboo ribs. His gaze is slightly down, smiling at someone offscreen to his right. 7. He raises the fully open umbrella a little further. 8. He tilts the fully open umbrella a little toward the RIGHT to cover a smaller unseen person; umbrella POLЕ slightly diagonal extending toward UPPER RIGHT, his smiling face fully visible beneath the red shade, other hand relaxed by his side. Only this one young man, no other person, no background.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelGlide.png</code></summary>

```text
[[P1]]
[[P6]]
Keep every pose, gesture, movement, the head position, red shoes and the exact leg angles in the FIRST reference, frame by frame, same sheet positions. Single addition: in every hand-painted cel she holds the SAME little visible scarlet wound string hand spool from reference two, with a small wooden handle. Her fingers gently wrap the handle. Just this one tiny reel, do not add any string itself extending from her hand, no kite or other objects, no trailing ribbon except her own waist sash. Never clip her feet, hair or any part of the spool. This is an eight frame floating GLIDE cycle through the air in a strong wind. All facing RIGHT in three-quarter side profile. Match the lifted arm and airborne position in the top and bottom rows of the first image exactly, airy near sleeve trails gracefully behind with the breeze. Her FAR hand reaches forward up and to the right, holding the tiny red hand spool against the empty space to her right at or above her eye level. A joyous smile.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelLift.png</code></summary>

```text
[[P1]]
[[P6]]
Keep every pose, gesture, movement, the head position, red shoes and the exact leg angles in the FIRST reference, frame by frame, same sheet positions. Single addition: in every hand-painted cel she holds the SAME little visible scarlet wound string hand spool from reference two, with a small wooden handle. Her fingers gently wrap the handle. Just this one tiny reel, do not add any string itself extending from her hand, no kite or other objects, no trailing ribbon except her own waist sash. Never clip her feet, hair or any part of the spool. Sequence of one graceful LEAP through the air, facing RIGHT in profile. Catch the exact gathering of the loose skirt, elegant bending knees and pointed red shoes in the first sequence. On the way up as in the top row, she reaches forward then further and further up with her FAR hand holding the red reel. On the way down in the lower row, brings it down a little in front of her. Keep the reel just a little in front of her face and to her right, never obscuring her profile.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelPass.png</code></summary>

```text
[[P1]]
[[P4]]
Follow the FIRST reference as the exact key pose, proportions, height, layout and timing chart. Keep the precise LLQ face, look, colors and animation phases. The SECOND reference is for her face. The THIRD reference shows ONLY the shape of her small wooden hand reel with red string wound around its barrel, in the lower left corner. In every single frame give her this same red wound wooden reel held in the forward hand in front of the body, fully visible against the empty space on the right beyond her silhouette. This is a very small hand spool, only half the width of her head, about the size of an apple. Fingers visibly wrap around its little handle. Draw NO kite, no line, no thread trailing from it, NOTHING beyond the compact round scarlet spool. Her hand and the wooden spool form a single gesture. Don't let the red spool change color or disappear. Very important: entire figure within each cell leaving margin around shoes and hair. These are off-beat running animation frames. A continuous right-facing sprint cycle in side profile just like first reference, torso leaning toward the right, hair streaming behind to the LEFT, airy skirt surging in the breeze. PRECISELY preserve the eight DIFFERENT poses of her skirt, running legs and foot placement of the first reference, drawing the intermediate running steps as they are. The same red kite reel is IN HER FORWARD FAR HAND, held a little out in front of her, slightly above shoulder height, to the right of her body. Near arm pumps. A happy running smile.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelPivot.png</code></summary>

```text
[[P1]]
[[P6]]
Keep every pose, gesture, movement, the head position, red shoes and the exact leg angles in the FIRST reference, frame by frame, same sheet positions. Single addition: in every hand-painted cel she holds the SAME little visible scarlet wound string hand spool from reference two, with a small wooden handle. Her fingers gently wrap the handle. Just this one tiny reel, do not add any string itself extending from her hand, no kite or other objects, no trailing ribbon except her own waist sash. Never clip her feet, hair or any part of the spool. TURNAROUND sequence just like the first reference. She starts running facing RIGHT at top left, slows and turns to face viewer front-on in the top right and bottom left poses, then turns LEFT to engage in a run facing LEFT in the bottom right pose. Exactly mirror the progressive directions, poses and hair of the illustrated action chart. Preserve knee angles and balanced foot contacts in every cel. The little red spool is held in one hand just in front of her, slightly higher than chest level in frames 1,2 and 7,8. As she rotates toward us, the spool is cupped in both hands just in front of her at her chest height in frames 3,4,5,6. Do NOT lose her little reel at any time. One continuous turn. Clear direction change, looking LEFT in the bottom row.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelReach.png</code></summary>

```text
[[P1]]
[[P4]]
Animation action is smoothly BENDING DOWN TO PICK UP THE SMALL RED WOODEN HAND SPOOL FROM THE GROUND with her nearer hand, then standing upright holding it. Exactly match the heroine from the FIRST reference and her face from SECOND. The THIRD reference first frame is the final position: that tiny wooden hand reel with scarlet thread wound tightly around the barrel, no trailing string. Every shoe stays planted at the SAME baseline Y near the bottom in ALL cells, anatomically natural articulate flexion of knees and bend at waist, long loose hair swinging forward with inertia, adult body and same head size throughout. Free hand holds skirt. Bend all the way down. Blank alpha ABOVE crouching girl. TOP ROW from left: 1 standing tall glancing down with empty hands. 2 bending her knees a little and reaching forward and down with her EMPTY hand, waist bent 35 degrees. 3 folds deeply at waist and knees and crouches, reaching down almost touching ground with EMPTY hand. 4 DEEP SQUAT, face looks down, hand takes hold of the small red spool ON THE GROUND just ahead of her toes, heel raised. SECOND ROW: 5 still crouching very LOW, LIFTING the tiny scarlet reel from ground just to ankle height. 6 half straightening her knees, holds the little reel by her knee. 7 almost standing, holds reel near her thigh, still looking down. 8 fully standing in right profile, holds the small red spool out at waist height as in reference three. Each cel is entirely separate, NO words or numbers, NO arrows, NO shadows, no background at all. Hold size, watercolor and costume identical.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelRest.png</code></summary>

```text
[[P1]]
[[P4]]
Follow the FIRST reference as the exact key pose, proportions, height, layout and timing chart. Keep the precise LLQ face, look, colors and animation phases. The SECOND reference is for her face. The THIRD reference shows ONLY the shape of her small wooden hand reel with red string wound around its barrel, in the lower left corner. In every single frame give her this same red wound wooden reel held in the forward hand in front of the body, fully visible against the empty space on the right beyond her silhouette. This is a very small hand spool, only half the width of her head, about the size of an apple. Fingers visibly wrap around its little handle. Draw NO kite, no line, no thread trailing from it, NOTHING beyond the compact round scarlet spool. Her hand and the wooden spool form a single gesture. Don't let the red spool change color or disappear. Very important: entire figure within each cell leaving margin around shoes and hair. A full sequence of taking hold of the hand spool and then lifting it up to fly an unseen paper kite. All eight drawings in profile facing RIGHT, same slender silhouette with standing legs by each other, same size as the reference, a gentle wind lifts her hair and skirt to LEFT. Focus on her bright hopeful expression and the small red reel visible and held to her right. Top row: 1. She holds the small scarlet wound wooden hand reel just in front of her thigh with her FAR hand, looking down at it. 2. Lifts the hand reel in front of her at waist height, looking down at it. 3. Hand reel at chest height in front of her. Looking at reel, starts to smile. 4. Reel a little further forward, held out at her shoulder height, looking up to the sky. Bottom row: 5. Reaches forward and a little up with the little red reel in her FAR hand, looks up to the upper right. 6. Raises the reel a little further, elbow softly bent, spool at eye height one head length beyond her face. 7. Same pose even higher, reaching toward sky, eyes open, smiles, hair and skirt waving softly behind her. 8. Arm reaches up happily to sky, holding the small compact red spool high in the air with a bright little smile. The near hand stays relaxed by her side throughout. No kite, no string flying off the spool, just the red hand reel in her one hand.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangReelRun.png</code></summary>

```text
[[P1]]
[[P4]]
Follow the FIRST reference as the exact key pose, proportions, height, layout and timing chart. Keep the precise LLQ face, look, colors and animation phases. The SECOND reference is for her face. The THIRD reference shows ONLY the shape of her small wooden hand reel with red string wound around its barrel, in the lower left corner. In every single frame give her this same red wound wooden reel held in the forward hand in front of the body, fully visible against the empty space on the right beyond her silhouette. This is a very small hand spool, only half the width of her head, about the size of an apple. Fingers visibly wrap around its little handle. Draw NO kite, no line, no thread trailing from it, NOTHING beyond the compact round scarlet spool. Her hand and the wooden spool form a single gesture. Don't let the red spool change color or disappear. Very important: entire figure within each cell leaving margin around shoes and hair. This is a RUNNING cycle, continuous right-facing full sprint in side profile just like first reference. Lean forward, hair streaming behind to the LEFT, airy skirt surging in the breeze, red shoes. Preserve the exact pose of her airborne skirt, torso and feet at each phase of the source running cycle. Only ONE change: her forward FAR hand should hold the visible little red kite reel out in front of her, at or just above shoulder height, while the near arm keeps pumping energetically. Keep that reel nearly steady on the viewer's right of her body. A happy running smile.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangRest.png</code></summary>

```text
[[P1]]
[[P2]]
In every frame, his FEET stay nearly together, placed exactly on the same baseline at 91% down each invisible cell, relaxed upright posture, side view looking RIGHT. Keep all his limbs, head and bag inside each cell with clear transparent gaps between. He is standing in a gentle breeze waiting for someone he loves. IMPORTANT: relaxed open hands, not running, never fist, never stiff. TOP ROW four subtly changing animation poses: 1. Straight profile facing right, relaxed shoulders arms resting by his sides, soft smile. 2. Same, takes a breath, chest rises very slightly, chin up, slight movement in the fringe, bag strap flutters, almost identical pose. 3. Same pose, closes his eyes for just a blink, chin slightly lowered, shoulders relax. 4. Eyes open, small smile, gaze slightly down and to the right. BOTTOM ROW a sequence of greeting and reacting: 5. Still facing right, one hand comes up to lightly hold the crossing strap at the chest. 6. Still right-facing profile, raises the hand to give a small wave near his cheek with open fingers, palm showing toward viewer, tender excited smile. 7. A quarter-turn of upper body to the viewer's right, feet still near together, arms going down, smiling, both eyes now visible. 8. A perfectly frontal portrait, both feet pointing outward slightly, both hands down at his sides, warm bashful smile for a photograph, both eyes open to viewer. Just him, no props or other characters.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangRun.png</code></summary>

```text
[[P1]]
The first reference shows the watercolor style, layout and key poses for a running cycle. Replace the girl in every position with a NEW full-length painted man from reference two. Draw only our original young adult East Asian man LYJ from the second reference. Charming slim tall long-legged in his mid-twenties, slender but athletic, beautifully drawn small warm oval face, gentle almond eyes, warm slight smile; neat straight short black hair with irregular soft short fringe shading his forehead and close-trimmed sides, clean-shaven, no glasses. Exactly the same clothing as the reference, loose deep indigo navy short sleeve crewneck tee, long drapey charcoal trousers, white low-top trainers. A tiny simple silver wristwatch on his near wrist. One small off-white canvas cross-body messenger bag with a slim ivory strap diagonally across the back, the small bag bouncing behind him at his back hip. No hat, no backpack, no jacket.
The SAME man runs towards the RIGHT in strict side profile throughout, slight forward lean from his hips, expressive arms bent at the elbows pumping alternately, relaxed hands, delicate lively hair. Keep him approximately 7.3 heads tall. Eight DIFFERENT consecutive poses form one full human run cycle ordered across top row then lower row, smoothly alternating near leg and far leg, clearly distinguishable darker shadow on far leg and far arm as they exchange, anatomically convincing. Top row one step: 1. Near foot reaching out forward-right to land, far foot lifted high behind, near elbow swinging back. 2. Near knee bent taking weight under chest, far heel up just behind him, head dips. 3. Near leg pushes backward against ground and far knee comes forward and up, near hand pumps forward. 4. Flying stride, legs split wide, far leg extends forward and near leg kicks back, near arm forward. Bottom row second step: 5. Far foot reaching forward-right to land, near heel raised behind, near hand forward. 6. Far knee flexed under body, near knee passes under pelvis, torso dips. 7. Far leg pushes backward and near thigh reaches forward, near elbow swings back. 8. Flying stride, near foot forward, far heel kicked back, near arm back. No duplication of identical poses. Keep all eight men facing RIGHT. Show only the running young man.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangSparrow.png</code></summary>

```text
This is a precise hand-painted 2D game animation sheet in landscape 16:9, real PNG alpha. Paint exactly eight separate single-character full-body cels in an invisible 4-column by 2-row grid. For each row, centers at 12.5%, 37.5%, 62.5%, 87.5% of width. Give each cell breathing room with empty transparent margins on all sides, clearing hair, shoes and belongings within its own cell. Consistent protagonist, line weight, scale and lighting for every cel. Absolutely empty transparency, NO glow, NO outer white outline, NO cast shadow or ground, NO text or labels, NO border or grid marks, NO background. Richly pigmented silhouettes and subtle delicate watercolor granulation inside each silhouette, clean feather-light brown ink contour and tiny warm ochre highlights on the sun-facing edges. 
Paint the little visitor at their balcony window. Only the SAME small round fluffed-up Eurasian tree sparrow, chestnut cap, soft cream cheek with a black tiny spot, bright eye, ochre-brown and ivory patterned wing feathers, short beak and tiny pink-brown feet. Adorable rounded bird, painted in elegant traditional Chinese watercolor and fine sepia ink, the bird on the windowsill of the reference. Each pose in profile facing RIGHT. No branch, no windowsill, no room, no scenery or shadow, only bird. Keep exact same body size through the animation. Top row a perched bird lifting off: 1. Perched feet down, wings folded, head looking right slightly up, feathered belly puffed round. 2. Same, tilts its head down peering right. 3. Leans forward in a deep bow pecking at a seed on the ground. 4. Crouches for flight, wings beginning to loosen away from body, wide alert eyes. Bottom row: THE SAME round little bird flying to the RIGHT in a complete flapping wing cycle. 5. Taking off, feet curled, both wings fully raised, upward sweep all the way overhead. 6. Flying horizontally, wings extended out level toward viewer with warm brown feather detail and tips separated. 7. Flying horizontally, wing tips sweeping down well below belly. 8. Flying horizontally, wings flex upward through the wrists halfway open and curling back. All wing tips contained completely in assigned cell with breathing room.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangStep.png</code></summary>

```text
[[P1]]
[[P7]]
PRIORITY ONE: Follow the FIRST reference image as a strict identical skeletal pose chart for all eight of the new drawings. Position each shoulder, elbow, wrist, hip, knee, shoe and heel EXACTLY as marked on the pose chart, at the same angle. Do not adopt its graphical style! The white and flat-color board is only for precise pose and framing, NEVER for style. Repaint every frame from scratch as exquisite authentic traditional watercolor artwork in EXACTLY the rich artistic quality, gentle lighting and costume detail of the SECOND reference. Same young man, no extra props. Cycle of a relaxed everyday walk toward the RIGHT. A measured, elegant stride with relaxed fingers and friendly light smile, walking in a breeze. Differentiate the lighter NEAR arm with watch from the darker FAR arm without a watch which reaches opposite the lighter arm. Keep back foot flexing to toe-off naturally and hips moving over a supporting leg completely upright, no marching steps. Keep each hairstyle, wristwatch and ivory satchel consistent. No flat cartoons, no stick limbs, no cutouts, no background, no visual guide lines. Transparent canvas.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangSupper.png</code></summary>

```text
[[P1]]
[[P2]]
Full sequence of sitting down and then eating hot soup. SECOND image is only a color and storytelling reference for the light. The final must still be a transparent isolated animation sheet. In every cell he is facing RIGHT in strict profile toward the empty transparent space on the RIGHT. No other person, no chair, no table, no furniture, no background. The invisible stool is present in his poses ONLY, no part of it drawn. Keep him the exact same body size and 7.4-head-tall proportions as reference, no foreshortening, feet near baseline at 91% down each cell. For the seated poses, there must be more transparent room at the top above his hair; his thighs are horizontal as if sitting on an invisible chair facing RIGHT, knees at 90 degrees, lower legs vertical below, white sneakers both flat on the ground. Eight KEYFRAMES for one continuous movement.
TOP ROW, left to right. 1. Bends a few degrees forward, knees just starting to bend, arms low relaxed, looking toward his seat. 2. Knees bent, hips dropping behind him, leaning slightly forward, arms out a little for balance. 3. Almost seated, knees bent about 75 degrees, hands reaching forward as if reaching for bowl on invisible table at waist level. 4. Sits on invisible stool, thighs horizontal. Holds a small white porcelain bowl with a fine blue trim in left hand just over his lap, two dark slender chopsticks in right hand. 
BOTTOM ROW: SAME fixed seated position in all four keyframes, legs don't move. A small white porcelain bowl with fine blue trim and delicious pale gold soup in left hand, two dark slender chopsticks held correctly in right hand. 5. Smiling at unseen friend on right, holding the porcelain bowl lifted just above waist level. 6. Raises bowl a little further to chest level, looks downward at steaming bowl, brings chopsticks in toward bowl. 7. Leaning his head slightly forward, raising bowl closer to his lips, right hand holding chopsticks next to bowl. 8. Smiling eyes closed, one small sip from rim of bowl in contact with lips, chopsticks in other hand. Distinct complete poses with no chair visible ever.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangSwallow.png</code></summary>

```text
[[P5]]
A SQUARE isolated game prop sheet divided into FOUR invisible equal quadrants, centers at 25% and 75% of width and height. Exactly FOUR carefully detailed warm objects for a beautiful spring meadow. Design one traditional red Chinese swallow-shaped PAPER KITE with a tiny forked swallow tail, gracefully swept pointed wings, red vermilion silk and hand-painted pale peach and white plum blossoms along the wings, fine bamboo spars beneath, in exactly the emotional painterly style of the red kite in our first two references. This is a beautiful shaped kite made of translucent paper and bamboo, not a live bird. NO strings, NO long trailing ribbons, NO tassels. These will be hand-animated separately. Make sure all four objects match in scale of detail, balanced lighting with warm sun highlights and featherlight blue-grey scene shadows within the painted objects.
UPPER LEFT quadrant: the full vermilion swallow paper kite, wings fully outstretched, seen straight on from below while flying, symmetrical, beak pointing UP, small bifurcated tail at the bottom and a little visible golden bamboo bridle knot at its center; shape full and open. Keep the two tips of the bamboo wings safely inside the first quadrant. NO ribbon tails. 
UPPER RIGHT: The exact same kite at rest, lying FLAT as if on soft grass, seen at a low diagonal three-quarter angle like a paper folded swallow with head toward the left and two wing tips swept toward right. No grass under it. Tail tips end cleanly, NO long ribbons or strings.
LOWER LEFT: One lovely detailed old wooden hand spool of scarlet silk kite string on a honey-brown hand-turned spindle, on its side in three-quarter view. The silk tightly wound around the middle, red and ochre, a small almond-shaped handle. Entire object, no trailing string.
LOWER RIGHT: One red ribbon tied around a slender short wooden tent peg used to hold the kite-line down at a grassy hill. Peg upright, with a small red bow tied around its upper third. At its base a tiny single tuft of soft new spring grass and three tiny white daisies on very short stems. Nothing else. 
Draw only these four unique objects with ample transparent air between the four separate props. No characters, no dog, no floor, no background, no trailing line attached to objects.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangThermos.png</code></summary>

```text
[[P1]]
[[P2]]
A tender stargazing animation sequence. SECOND reference is for the vacuum flask design only, a simple cylindrical brushed SILVER steel thermos with a small silver cap (cylindrical lid can be used as a cup), no text on it; use a smaller thermos, about his forearm length. Third reference is just a color reference for very subtle polar green highlights on hair edges and silver steel, no scene. Same young man facing RIGHT in perfect side profile, feet completely stationary and standing close together at same 92% baseline in all cells. Keep exact height, face and clothes from first reference. 
Top row: 1. Standing in right profile, smiling, one hand reaches for his satchel as though to retrieve flask. 2. The small silver thermos comes out of the satchel, held beside his hip. 3. Holds it upright in both hands in front of him just above waist, looks down. 4. One hand twists the silver cap open while holding the flask steady in his other hand. 
Bottom row: 5. Smiling warmly with closed eyes and leaning forward at waist toward the RIGHT by 17 degrees, forehead extended toward an unseen companion, keeping thermos upright at his own waist in near hand and the little metal cup in his far hand close to flask. 6. A tiny bit deeper in the same gentle forehead touch, head tilted gently down, eyes closed with a smile, leans toward RIGHT forward by 22 degrees, thermos and cup kept low close to body. 7. Straightens up again eyes open, still holding thermos upright just above waist, slight smile looking up at the sky. 8. Completely upright, holding silver thermos and cup, head tilted back, eyes turned high upward, delighted to see stars in the sky far above. Show only him and what he holds in full. No other person, no background, no stars or decorations anywhere.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangTufts.png</code></summary>

```text
This is an original transparent watercolor prop atlas, 1:1 square canvas. Match the fine stippled dry-edge hand-painted grasses and windswept movement in the first reference and prop treatment from second. Paint ONLY exactly FOUR separate, low, wide dense tufts of windblown meadow grass in an invisible 2x2 grid on fully empty PNG alpha, one tuft per quadrant at center 25%,25% /75%,25% /25%,75% /75%,75%. No other subjects or scenery from references. Each tuft is wider than high, a low asymmetrical dome of upright long, fine elegant tapering leaf blades curving towards the right in a breeze, with a dense heart of deep shadowy forest teal at the bottom, sparse tips sunlit straw yellow, dry textured dark turquoise, jade and pine green blades rising to pale celadon, lemon green and golden ochre seed heads, warm white little daisies. Each tuft compact and distinct silhouette, flat fuzzy horizontal base, no soil or roots, no rocks, no ground or shadow underneath. Top left rush grass with long white flumes bending right, top right wild daisies and thin fresh spring grass, bottom left dense arching dark green reeds and three yellow poppies, bottom right a tall windswept lemon grass catchlight. Finely painted using granular watercolor, unforced soft edges, translucent shadows, each tuft must largely hide a small dog behind it. Safety margins of at least 4% empty transparent pixels on all four sides of each quadrant, no clipping, separate shapes, no overlaps, no characters, no creatures, no lettering nor lines, no grid, no white paper backing, no checkerboard. Only four full, carefully resolved luminous isolated grass tufts on empty alpha.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangTurn.png</code></summary>

```text
[[P1]]
[[P2]]
Create exactly eight full-body poses of ONLY THE MAN from first two references, matching his height and style. Put him on the feet baseline y=94% in all 8 frames, planted with his feet close to the center of each invisible cell. He is doing ONE HALF TURN FROM RUNNING RIGHT THROUGH A FRONT VIEW TO RUNNING LEFT. Copy the timing, stance, direction of movement and angle of the face and shoulders frame by frame from REFERENCE THREE, but REPLACE HER entirely with the MAN LYJ, his very short tousled dark haircut and long charcoal trousers and navy t-shirt and satchel. Absolutely no woman or skirt or long hair. TOP ROW 1. running side profile RIGHT, long stride, right foot landing. 2. brakes on that right foot as his chest turns one quarter to the viewer, free foot swings down under hip. 3. slows to nearly upright stance on two feet, turning his shoulders, looking at the viewer with warm smile, chin still a little to right. 4. facing straight at viewer, face and torso directly to camera, both feet planted near together. BOTTOM ROW 5. Still front facing, eyes and chin turn LEFT. 6. Body now turns LEFT three-quarter, left foot lifts. 7. Pure side facing LEFT, he takes his first quick short step to LEFT, bending forward, right foot pushes off behind on his toes. 8. Running to LEFT in side profile, first long stride. Give him natural elegant gestures, keep his face and anatomy exactly like the male painting, proportionally long slim legs, delicate wristwatch, all his clothes, white sneakers, small crossbody bag moving naturally. No other character and no objects or scene. Show all eight complete feet inside each frame.
```

</details>

<details>
<summary><code>Assets/Resources/Paintings/InkYangWalk.png</code></summary>

```text
[[P1]]
[[P2]]
A NEW WALK cycle, NOT running. In every cell the same tall man faces right in side profile, walking leisurely to meet his lover, torso straight UP, head up and smiling gently, relaxed long arms swinging loosely at his sides, open fingers; his elbows never bend above the waist. His feet remain near the ground at all times. Put his head 10% down from the top of the cell and shoes 93% down. A clear slow heel-to-toe walk. Eight successive phases of a full alternating walking cycle: 1. Contact, near foot reaching forward toward RIGHT with heel just landing, far foot planted BEHIND with toe down, near arm swung back and far arm forward. 2. Down, takes weight on flat front foot, front knee bends, rear foot begins to lift, shoulders dip a little. 3. Passing, near leg vertical and straight under body, far knee bent passing by in the swing, both hands lowered. 4. Up, near leg behind him as heel lifts, far knee raised forward and beginning to straighten, near arm lightly forward. 5. Second step contact, far foot landing with heel on ground ahead, near foot trailing behind with toe still touching, near arm in front and far arm behind. 6. Second step down, weight over flat far foot with bent knee, near heel lifting just behind. 7. Passing near knee forward over planted straight far leg, hands lowered. 8. Up, near knee extending forward as far heel lifts behind him, near hand back behind hip. Natural easy walking gestures. Show clear differentiation between near and far limbs in every pose by having his watch on the near wrist, far arm and leg more muted and slightly shadowed. Vary the poses distinctly.
```

</details>
