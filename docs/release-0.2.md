# QRIS · 风从海上来　v0.2.0

2026 年 12 月 23 日 · Apple 芯片 Mac · macOS 12 及以上 · 私人本地版

打开 `QRIS.app`，沿海堤向右走，在第一道光下按 E 取票。前一版有进度时，标题会显示「继续旅程」。想从头看这段故事又保留原来的位置，可以在应用所在目录执行 `open -n QRIS.app --args -qrisGuest`。访客模式不读写旅册，手动保存的照片仍留在本机。完整操作见[游玩说明](../README.md)。

## 这一趟的变化

- **两张票。** LLQ 和另一个人分别从临港、嘉定出发。两人坐在台下，台上另有演员。散场时还没聊完的话，接到下一次见面。之后是苏州河、龙华寺和海上的风车，接着是罗山路的日常与沪杭之间的往返。在京都，LLQ 翻到旅册的空白页，开始设想戒盒、小狗、极光和八十岁以后。详见[完整旅册](journey.md)和[创作依据](direction.md)。
- **人物和风。** 沿用已选定的披发造型及整身动画。转身时可以放开方向键或再次折返，游泳有八个划水姿势。标题的发梢、燕尾和风车各自运动。雨落在伞上，列车载着人穿过两城。
- **脚下的画。** 从七层塔到连续桥面，坡度跟随实际可行走的高度。补齐罗山路十处屋顶、京都七段踏面、草地九段岸线和五段冰岸。树脚与野花按坡面落地，水下的鲸、鱼群和海草分别运动。可从[场景画稿与内置 imagegen 提示词](foreground-art.md)逐章查看。
- **旅册和进度。** 修正方向键映射。选中未找到的信后，线索留在页底，移动选择时消失。修正持续向右走到章末时写出的越界位置，兼容旧桥面和过去超出终点的进度。重访单章保留主线位置。
- **载入。** 构建时根据真实按键路线生成画稿读取顺序。游戏分批预读下一段所需的纹理，在换章后回收久未使用的画稿。去掉工程未引用的 Unity 2D Animation 包，其余包版本沿用原有锁定文件。

## 验收范围

| 检查 | 结果 |
| --- | --- |
| 资源与输入 | Unity 6000.7.1f1 校验 148 张纹理、640 个字形、48 段 48 kHz 立体声音频和 47 条键盘、手柄及鼠标绑定。 |
| 九章路线 | Unity 与 .NET 分别通过 64 / 64 组。按 24、30、45、60、75、90、120、144 Hz 推进模拟，组合普通或轻盈、引导开或关、零信或十八封全收集。每组逐句检查 37 句主线独白，走完最后三个去处。频率为模拟时间步长，不代表不同机器上的帧率。 |
| 操作与恢复 | 十组边界测试覆盖急转、游泳、车厢、漏收线索、失焦、留影、九章出口和存档损坏恢复。原生工具另有 79 项画面与流程检查。 |
| 旧版兼容 | 用 v0.1 的编码器生成 522 个落脚点样本，新版全部正常恢复。另检查了九个旧版越界样本和每章末尾持续向右时的保存与恢复。本机已有旅册和备份的 SHA-256 均保持原值。 |
| 逐帧检查 | 原生版以 60 Hz、普通模式、开启引导完成全收集。检查 33,806 帧的顶点、索引、纹理坐标及批次范围，没有发现非法值。 |
| Unity 实时运行 | 在 Play 模式以虚拟输入设备操作四个方向、取票、跳跃、读线索、开关取景、暂停和返回安全位置。九章与终章预读检查通过。结束时控制台错误与警告均为零。实体手柄尚未测试。 |
| Mac 应用 | 用访客模式打开解压后的应用并检查标题。窗口控制中断后，在单独编译的测试副本里用 Unity 输入系统复测方向键、E 取票、旅册线索、留影、复位和退出。连续切换 15 次章节后，常驻纹理回落至 48 张，当章画稿完整。测试副本正常退出，早期版本的两条 ComputeBuffer 释放提示未再出现。 |
| 从源码重建 | 在空目录解压并重新导入，重新构建出签名有效的 Apple 芯片版应用。独立复跑 .NET 与 Unity 验证，并核对全部预告校样。交付工程未包含临时注入的测试脚本。 |
| 预告 | 25 个镜头，1920 × 1080，60 fps，共 5,834 帧，约 97.23 秒。152 个现场音效，AAC 立体声，综合响度 −14.8 LUFS，真峰值 −1.8 dBTP。整片解码通过。重建后 75 张首、中、尾画面及两份事件与位置记录的校验值相同。 |
| 跨运行环境 | 同一路线在 Unity 与 .NET 的 1,710 个采样点按键和剧情标志相同，861 个音效的帧和名称相同。文本记录中横坐标最大相差 0.1 个世界单位，音高倍率最大相差 0.0001。 |

本机应用采用临时签名，未做 Apple 发行公证。交付目录中有可打开的应用、应用压缩包、工程源码包、预告和场景图。可在该目录运行 `shasum -a 256 -c SHA256SUMS` 检查四个文件，再运行 `codesign --verify --deep --strict QRIS.app` 检查应用。工程压缩包保留源代码、场景、原画、配乐及授权说明，排除本机存档、聊天记录、缓存和验收日志。

## 从源码复测

解压 `QRIS-source.zip`，进入 `QRIS`。构建使用 Unity 6000.7.1f1 的 MacStandaloneSupport 和 Unity CLI 1.4。先关闭该工程的编辑器。已有的文字和音频资源可以直接使用。

```bash
bash tools/build.sh
bash tools/package.sh v0.2
```

下列独立复测使用 Apple 芯片、macOS 13 或以上、Xcode 命令行工具和 .NET 8 SDK。原生测试工具使用相同的玩法代码和内存旅册。

```bash
bash tools/dev.sh --edges
bash tools/dev.sh --journey matrix
bash tools/dev.sh --screens
```

需要重录预告时，先将 FFmpeg 和 ffprobe 加入 PATH，使用带 NumPy、SciPy、SoundFile 和 mido 的 Python 3。默认使用工程内的成品声音，有本地无损混音时优先读取该版本。单独运行 `bash tools/preview.sh` 可只检查每个镜头的三个位置。

```bash
bash tools/preview.sh record
python3 Music/Preview.py
bash tools/package.sh v0.2 Builds/QRIS-preview.mp4
```

已有场景拼图时，可在打包命令末尾再附加 `Builds/QRIS-scenes.jpg`。更改游戏台词并加入新字后，运行 `bash tools/font.sh` 重建字形再构建。该脚本使用 pkg-config、FreeType 和 libpng，首次运行会下载思源宋体的 Noto Serif SC 字体文件。

## 开发参考

本次核对了 Unity CLI 的 `SKILL.md`、`references/build-run-test.md`、`references/playmode-verification-loop.md`、`references/integration-advanced.md`，以及 `unity-pipeline/SKILL.md`、`unity-package-management/SKILL.md`。项目内 Unity Pipeline 1.2.0 的参考为 `Documentation~/connectivity.md` 和 `Documentation~/commands/` 中的 `scripts.md`、`editor-lifecycle-and-observability.md`、`runtime.md`、`wait.md`、`build-and-compilation.md`、`scenes.md` 与 `package-manager.md`。
