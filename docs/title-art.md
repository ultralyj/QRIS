# 《风从海上来》标题画与雨中行程

## 画面和动作

标题的底稿是 `Assets/Resources/Paintings/TitleAirLoose.png`。它保留了 LLQ 的眼镜、脸侧碎发、指尖、日轮和远桥，颈后露出肩背。美术坐标按 1671 × 941 计算，底稿和全部动效一起映射到 1600 × 900 的纸面。标题和选项使用原菜单坐标。

- `TitleHair.cs` 用十组从发根出发的弧线控制不同长度的发束。沿每束头发依次铺上湿墨、深色内层、透光的末梢和单根发丝，风从发根向发梢传递。衣服上另有一层随发束移动的浅影。
- `TitleKite.cs` 让红线贴住指尖、掌心和袖口，随手腕一起移动。双翼沿折痕起伏，飘带随翻面的角度改变宽度和透光度。
- `TitleCoast.cs` 让 LLQ 的头肩和背部随呼吸轻动，重心略微转移，袖口和衣摆跟着风动。日轮、云缘和远桥固定。平稳模式保留 v0.2 的静帧和菜单反馈。
- `RainWalk.cs` 记录每一幅人物画的脚底和手位。`InkGust` 提供站姿和跳姿，`InkRainWalk` 提供八格步态，`InkRainTurn` 提供八格握伞转身。会合后，LLQ 一只手握伞，另一只手与 LYJ 相握。LYJ 用另一只手托住她的小臂，配合她的步幅收脚。桥头按 E 后，两人面对面抬手。两组新动作见[共伞画稿](art-0.2.2.md)。
- `PaperUmbrella.cs` 将伞尖固定在握把的右上方，随雨势调整斜率。伞骨长度单人为 55，双人为 83。十四片红油纸分别着色，带细镶边、竹骨和伞尖滴水。`Weather.cs` 在伞面处截断下落的雨线。
- `TitleStation.cs` 让玻璃雨棚落在站台上，柱脚和长椅留出开门空间。两站共四级石阶有落地支架。站台端部随地面绘制，画面外的站牌被剔除时，弧形包边和梁托仍然保留。
- `TitleTrain.cs` 将原画门槛 (235, 431) 和 (1821, 431) 对准车厢碰撞的两个端点，第 512 行的四只车轮与轨顶相接。进出站道路、站台和过道在世界高度 626，轨顶在 691.772。缩放以站台为中心。车内短跳，停车时门口可正常起跳。旧路段存档由 `Stage.RestoreRailBookmark` 校验后转换。

## 离屏检查

从仓库根目录运行。离屏播放器使用内存旅册，目录为 `.work/title/`。编译好原生播放器后也可用同样的参数调用 `QRIS --title`。

```sh
bash tools/dev.sh --title
bash tools/dev.sh --title audit
cmp .work/title/still.png .work/title/still83.png
bash tools/dev.sh --title rain
bash tools/dev.sh --title rail
bash tools/dev.sh --title film | ffmpeg -y -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 -c:v libx264 -crf 15 -preset fast -pix_fmt yuv420p -movflags +faststart .work/title/QRIS-title.mp4
bash tools/dev.sh --title rain film | ffmpeg -y -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 -c:v libx264 -crf 15 -preset fast -pix_fmt yuv420p -movflags +faststart .work/title/QRIS-rain.mp4
bash tools/dev.sh --title rail film | ffmpeg -y -f rawvideo -pixel_format bgra -video_size 1600x900 -framerate 60 -i pipe:0 -c:v libx264 -crf 15 -preset fast -pix_fmt yuv420p -movflags +faststart .work/title/QRIS-rail.mp4
```

标题的 `audit` 对普通、平稳模式各按每秒 60 帧检查一分钟，跟踪人物各处的位移、红线与手的接触、背景漂移和红纸边距。雨中检查覆盖站姿、腾空、单人行走、两人同行、张伞、转身、折返上车和桥头按 E 的结尾。详见[试玩检查记录](review-0.2.2.md)。

列车试跑从杭州东站已经发出信号的存档进入，按下方向键和撑伞键，进入车厢后向两侧移动，抵达上海虹桥后折返。程序会检查往返状态、车内收伞、跳跃、移动范围、轮轨接触、脚点高度以及九个旧档。

## 画稿来源

这里的画稿由内置 imagegen 生成或在项目已有画稿上重绘，均存放在 `Assets/Resources/Paintings/`。第一稿行走动作只用于校对手位，游戏使用第二稿。以下保留生成时的英文提示，便于复查。

### TitleAirLoose.png

参考源为 TideAir.png。

```text
Use case: precise-object-edit. The attached image is my original title painting for a watercolor animation. Prepare a clean layer underneath the wind-blown hair. Change only the hair length: remove the long hanging section that covers her entire back so we can animate its length separately. Her remaining loose tousled dark hair meets the nape of her neck, just touching the shoulder. Preserve wispy tendrils around the face, the crown and the ear, NO bun or hair tie, no flower, no windblown length, no ponytail. Reveal the shoulder and back of the same ochre silk cardigan and the sky behind where the large dark lock had been. Keep exactly the same 16:9 framing, subject scale, position and camera, adult female character, glasses, her fingers holding an invisible thread, yellow silk, ivory skirt, loose brushstrokes, beautiful ivory watercolor paper, sun, sky, birds, sea and bridge. Preserve the open empty sky at the left for our title. Delicate natural pigments, transparent washes and very fine pencil lines. No text or symbols, no other objects.
```

### InkRainWalk.png 第一稿

参考源为 InkRain.png。

```text
Use case: background-removal. EDIT this art sprite sheet for an original watercolor platform game, preserving all eight painted drawings in place as closely as possible. Completely remove the pale gray halos and white wash BEHIND all figures. The entire canvas behind the characters must be absolutely clear alpha 0, including the space under their shoes and the fine spaces between their legs, arms, ribbons and hair. NO white, painted background, tile, shadow, gray halo, aura, glow, outline or colored spill. A 16:9 transparent PNG, 4 columns 2 rows of equal-sized cells, eight full-body figures each wholly inside its own cell including feet and hair tips. Keep the eight existing poses and positions as-is for a side-view rightward walking cycle. Preserve her long loose dark hair streaming backward, delicate round spectacles, golden ochre silk cardigan, ivory pleated skirt, narrow red trailing ribbon belt, brown leather Mary Janes and the character's scale and position. Keep two hands closed around an invisible rod in front of her chest. NO actual rod or umbrella or additional objects. Keep the same watercolor brushwork. No labels, no frame, no shadows on the ground.
```

### InkRainWalk.png 定稿

参考源为 上一步透明行走稿。

```text
Use case: precise-object-edit. This is my watercolor walking cycle, eight complete drawings in a transparent sprite sheet. Redraw ONLY both forearms and hands in EACH of the eight figures to move both hands forward into the empty space in front of the face. Each figure is a young adult woman striding RIGHT in side profile, holding a future upright umbrella; extend her forearms slightly to the RIGHT in front of her. There MUST be a visible clear gap between her chin and her upper hand. Hold her small hands closed, one directly above the other, knuckles to the right, both fists aligned around a single INVISIBLE vertical pole a handspan forward of the tip of her nose. The upper fist is at chin height but 42 pixels to the RIGHT of her chin. The lower fist is at upper chest height beneath it, 40 pixels in front of her chest. Her elbows are still tucked in front of her abdomen, and her sleeves are still that beautiful flowing ochre silk. No object visible between her hands, NO actual umbrella, NO pole or rod. The hands and sleeves should make the same natural gesture in each cell. Preserve the reference sheet's identical layout and registration and eight individual poses below the waist. Preserve the adult woman's face, glasses, loose flowing hair, ochre silk top, red ribbon belt, pleated ivory skirt, brown Mary Janes and original watercolor textures. Keep all otherwise unchanged. 16:9 PNG with fully clear transparent background, no shadow, glow, haze or white outline. 4 columns 2 rows evenly spaced, no gridlines, all eight figures seen from head to feet, no text or labels.
```

### InkRainTurn.png

参考源为 InkTurn.png。

```text
Use case: precise-object-edit. Edit my existing watercolor sprite sheet to give this adult woman's hands a shared umbrella-holding gesture. KEEP THE EXACT SAME EIGHT FRAMES INCLUDING THE RIGHT TO LEFT PIVOT through a frontal view. In each individual drawing, repaint only the arms and hands to make her hold an INVISIBLE vertical rod with both hands in front of her upper chest; one fist near chin height, one below at chest height on the SAME invisible vertical line, small natural knuckles. Elbows near her sides. No actual rod, no actual umbrella. Hands should be clearly forward of the face by at least a palm width in both profile views. In the front views draw her two closed hands next to each other one directly ABOVE the other at her chest. Preserve the precise pose, foot positions, gaze, facing direction, face and glasses in all eight cells on the original 4-column 2-row grid. Preserve her loose windblown dark hair, ochre silk top, little red ribbon belt, brown Mary Jane shoes, ivory pleated skirt, and delicate watercolor brushwork. No outlines around the characters, no haze or glow. Transparent png 16:9, each drawing head-to-toe complete within its own cell, no background, no shadow, no text.
```

### TitleStation.png

参考源为 独立绘制。

```text
Use case: illustration-story. An original extremely refined and delicate freehand watercolor illustration with a truly transparent background, one full-span railway platform canopy as an isolated prop for a 2D game. Strict straight-on orthographic side elevation, one wide low curving roof stretching almost edge to edge, outer width : height approximately 2.4:1. A contemporary Chinese high speed rail platform rain shelter, lyrical light architecture, two slender sculptural forked steel columns of deep ultramarine blue near the sides branching like trees into arched ribs supporting a feather-light curved wing of pale blue glass and dark matte blue steel. Fine details of exposed eave beams, drain pipes, slender dark steel trusswork. A thin band of warm golden lights under the translucent roof. The entire space beneath the canopy and between and beyond the columns is completely open, empty and TRANSPARENT. Entire object fully inside image, top edge and flat feet both visible. Sky blue, blue-grey, indigo, soft amber, muted teal pigments. Beautiful watercolor washes, granulation on rough coldpress paper, fine pencil lines, softly bleeding delicate edges in a dreamy original video game style. No station names, clocks, signs or letters, no decoration at center under canopy: those are added later by hand. NO background, NO ground or platform or rails, NO train or seats, NO people, NO white haze or glow. Alpha zero outside this isolated architecture.
```

### TitleTrain.png

参考源为 独立绘制。

```text
Use case: illustration-story. An original, exquisitely hand painted, isolated side elevation of a SINGLE long streamlined Chinese high-speed passenger train carriage for a dreamy watercolor platformer. A strictly orthographic side cutaway view with the near wall removed from the middle so a game character can walk in the empty illuminated train. The ENTIRE train visible and isolated, stretching across the FULL WIDTH of a wide landscape png with empty transparent padding above and below. The whole subject is around 4.8:1 width-to-height ratio: lower edge dead flat horizontal. Pointed tapered bullet train nose to the right, a similar but slightly shorter tapered end to the left, streamlined modern ivory-white skin, a very thin cinnabar red waist stripe, warm golden lamp on the nose, curved midnight blue driver windshield, little indigo bogies and wheels, finely painted mechanical detail underneath. The middle 75 percent of its length is a long contiguous, brightly lit open cross-section showing the cozy interior of this train car, ABSOLUTELY FLAT continuous very thin amber floor line along its bottom. Along the back wall of the spacious EMPTY passenger cabin a row of large rounded rectangular aqua windows, rainy blue light and distant pale mountains visible through them, soft wooden window sills, warm overhead yellow cabin lights. Sparse hints of deep petrol blue seat backs BELOW the window sills. Completely clear aisle in front. Rich luminous transparent watercolor washes with subtle fine brown ink outlines, genuine textured paper granulation within the painted areas, softly bleeding colors, detailed storybook. No figures, no tracks, no buildings, no station, no cast shadow, no landscape outside windows, no text, no logos, no letters. Entire exterior area fully transparent alpha-zero.
```

