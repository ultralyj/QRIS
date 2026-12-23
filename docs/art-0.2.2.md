# 风从海上来 · v0.2.2 共伞动作与鞋音

[试玩检查](review-0.2.2.md) · [同机位对照与试听](../.work/v022/对照.html)

## 他回头看她

沿用 LYJ 的短袖、斜背包、白鞋和手表。画面中的挎包放到两人外侧，手表所在的手和 LLQ 的手相握，另一只手托住她的衣袖下沿。LLQ 的头发、眼镜、衣裙和八格跑姿沿用原画。转弯时两人共用转身进度，收伞以后仍能相扶。

| 新画稿 | 用在何处 |
| --- | --- |
| [InkYangShelter.png](../Assets/Resources/Paintings/InkYangShelter.png) | 八格奔跑。男主向前迈步，上身回向女主。她伸脚时他收脚，避免两双鞋在画面上撞到一起。 |
| [InkYangSteady.png](../Assets/Resources/Paintings/InkYangSteady.png) | 八格停步和抬手。桥头按 E 后，他停下来，转身用双手捧住她的手。 |

两张透明原画由内置 imagegen 基于本作人物画稿生成，由 [Canvas.cs](../Assets/QRIS/View/Canvas.cs) 登记。[RainWalk.cs](../Assets/QRIS/View/RainWalk.cs) 用两人手腕和脚底的画格坐标排动作，分别处理袖口、袖下的掌心和袖口前的指尖。伞面和 [Weather.cs](../Assets/QRIS/View/Weather.cs) 的避雨计算使用同一握点。指尖用同一幅画的局部再覆盖一次，在衣袖前后形成遮挡。

[向左跑](../.work/v022/shadow/after/assist-left.png) · [向右跑](../.work/v022/shadow/after/assist-right.png) · [折返车厢](../.work/v022/final/.work/title/train-pair.png) · [桥头](../.work/v022/final/.work/title/hand-e-236.png)

## 六组左右脚与一次落地

[原始鞋音](../Music/FlatSoles.flac) 是用 Sound 为本作生成的 10 秒鞋底接触声。工程中保留与原始 WAV 逐采样一致的无损 FLAC，制作文件放在 `Music/`，只有切分后的短音效放进游戏。[Foley.py](../Music/Foley.py) 分别选择左右脚的接触，保留短促的鞋跟与前掌声，再给不同地面加上轻微共振。雨站保留少量水声，光桥带一点明亮的余音。原始 WAV 和配套的 .dat 留在本机 `.work/v022/sound/sources/`。

| 游戏中的落脚处 | 文件名，不含 .wav |
| --- | --- |
| 木栈桥、房间与车厢 | wood、woodR |
| 石板、屋面与干燥的车站 | step、stepR |
| 光路、升降台、灯台、花瓣、叶片与极光 | lightstep、lightstepR |
| 第五章站台、石阶与雨中的桥 | slush、slushR |
| 草地、花园 | grass、grassR |
| 冰岸 | snow、snowR |
| 硬地跳落 | land |

其他表面的跳落沿用相应鞋音，按下落速度调节音量。落地后 90 毫秒内跳过过近的下一次普通脚音。移动距离、步态时钟和跳跃高度保持原值。可在仓库根目录单独重做这 13 条音效，命令会写入 `Assets/Resources/Sounds/`。

```sh
PYTHONPATH=Music .work/env/bin/python -c 'import Foley; Foley.footfalls()'
```

## 生成时的提示词

### 奔跑

```text
Use case: stylized-concept. Original hand-painted 2D character sprite sheet, for the artist's own watercolor game. Edit our supplied InkYangRest character model sheet to a new animation "Helping her along". Preserve this same lean, handsome young adult Chinese man in his twenties, fine tousled dark hair, kind face, warm light, slight pencil lines, navy blue-grey short sleeve cotton T-shirt, narrow ivory cross body strap and small canvas messenger pouch, charcoal taupe relaxed straight trousers, cream low sneakers, silver watch. Preserve his long slender adult body proportions and the exact textured transparent Chinese watercolor style of the supplied sheet.

LANDSCAPE 16:9. EXACTLY 8 whole-body hand-painted cels of this man alone, evenly spaced 4 columns by 2 rows of equal rectangular cells. All 8 figures stand entirely inside their cell, head to toe, same size, top of hair near 5 percent cell height, sole near 95 percent. Clean genuine TRANSPARENT background, all figures fully separated. No shadows, no ground, no rain, no lettering, no grid lines.

THE DIRECTION AND EMOTION ARE VITAL: he is moving TO THE RIGHT but LOOKING BACK tenderly toward the LEFT, slowing to help his partner over a wet bridge. All his shoes point to page RIGHT. His hips and steps travel RIGHT but his chest twists a quarter turn openly toward the viewer and his FACE turns back to PAGE LEFT, tipped just slightly down with a reassuring smile, glancing at the woman who would be behind him on the LEFT. BOTH ARMS form a single caring two-handed supportive gesture on the LEFT of his waist in every frame: the nearer hand is stretched toward the LEFT in a gentle open, palm-up offering, the other forearm reaches ACROSS his torso toward that same hand. The two open palms cradle a space a hand's width apart, at navel height well clear of the torso, ready to support someone's hand and wrist. One elbow slightly bent. Show his watch. Distinct anatomy, relaxed fingers. His partner will be drawn separately so only paint the MAN. Pouch resting on the OUTSIDE of his hip, on picture RIGHT, away from the outstretched hands. Do not show an umbrella or anything in his hands.

Hold this same kind turned-back upper-body gesture throughout, while varying only the legs in one moderately brisk, SMALL-STRIDE jog to the RIGHT. First row: left heel forward contact; left foot flat, right heel lifts; trailing right foot passes under hip, knee lifted; right lower leg swings forward. Second row: right heel forward contact; right foot flat, left heel lifts; left foot passing under hip; left lower leg swings forward. No bounding sprint or outstretched splits. Repeat his identical shirt, hair, limbs, proportions and coloring across all eight cels. Warm fine-brush East Asian watercolor, detailed and delicate as the original. Isolated transparent sprites with no matte, no background shape.
```

### 停步与抬手

```text
Use case: stylized-concept. Edit the supplied transparent watercolor character sprite sheet of our own game into the matching new sequence that happens when this same man STOPS WALKING to gently steady his beloved, who is offscreen left. Maintain exactly the same slim young adult Chinese man in his twenties, same warmly lit face, tousled short dark hair, same navy slate T shirt, charcoal loose straight trousers, ivory canvas bag at the RIGHT side of each figure, slim diagonal cream strap, silver watch and ivory sneakers. Match exactly the supplied delicate watercolor and fine pencil outlines. LANDSCAPE 16:9 with genuine clear TRANSPARENT alpha. Exactly 8 full body cels evenly placed in 4 equal columns, 2 equal rows. Same scale, adult proportions and colors, all isolated in the middle of their respective cells, hair at 4% and both soles at 96% of each cell's height.

He is STANDING STILL ON BOTH FEET in every cell, feet close, equal weight, a natural restful stance, shoes separated by about one shoe width. Both hands are held out gently toward the LEFT in all cells, as in the example, ready to cup his partner's wrist and elbow. Empty space between the open palms the width of one palm. Show both forearms and warm open hands clearly to the LEFT of the shirt silhouette, at the level of the lower ribs (40 percent of cell height). Only this man, NO PARTNER, his partner is drawn separately. No prop, no object in his hands.
Hand painted short turning sequence in reading order, subtly DIFFERENT pose in EACH cel.
TOP ROW: Cel 1 same upper body, glancing over to the LEFT, smiling, knees soften as he comes to rest; cel 2 feet settled and his eyes meet hers to the left; cel 3 his chest turns left toward the hands; cel 4 he rotates a little more left and shifts weight closer. 
BOTTOM ROW: All four face directly LEFT in profile, BOTH ivory sneakers pointing LEFT. Cel 5 his extended hands cradle hers at waist height, facing left; cel 6 he leans forward slightly looking down; cel 7 head gently lowered, both palms raise an inch together, cupping hers; cel 8 soft loving smile, his head tilts up to look left, hands still gently lifted and close. Keep shoulders soft, fully drawn realistic hands. This is an intimate moment of holding somebody's hand. All 8 stances completely grounded, NO long stride or running. No additional figures, floor, marks, shadows, frames, grids, text or background.
```

### 鞋底与木地板

```text
Studio foley. One nimble person in soft leather flats walks briskly and lightly on polished wooden floor, then gives a few graceful, light running steps. Very clear, dry and close. Alternating left and right shoes, the small tap of a low heel and a softer toe contact. Smooth hard wood underfoot. Each sound is short with air and silence between, no grit, no floor creak. No voices, music, or background noises.
```
