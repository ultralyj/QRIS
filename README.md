<div align="center">

# QRIS · 风从海上来

**一部手绘水彩风 2D 抒情叙事横版平台游戏**  
*A lyrical, hand-painted watercolor 2D narrative platformer built with Unity + Native .NET 8 / Metal*

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Unity](https://img.shields.io/badge/Unity-6000.7.1f1-black?logo=unity)](ProjectSettings/ProjectVersion.txt)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](Native/QRIS.csproj)
[![Platform](https://img.shields.io/badge/macOS-Apple%20Silicon-000000?logo=apple)](#快速开始)
[![Version](https://img.shields.io/badge/Version-v0.2.2-teal)](docs/review-0.2.2.md)

**简体中文** | [English](README_EN.md)

<br />

<img src="Assets/Resources/Paintings/TitleAirLoose.png" alt="QRIS · 风从海上来" width="88%" />

</div>

---

## 简介

**QRIS（风从海上来）** 是一段跨越九章的抒情旅途：从临港清晨的海堤启程，穿过苏州河畔、东海大桥、罗山路屋顶、暴雨中的沪杭高铁、泉州红砖古厝、京都花见小路与想象中的极光之海，最终走向八十岁的餐桌与三个去处。

沿途没有死亡惩罚，留给玩家的是风穿衣袖的律动、十八封藏在岔路上的图画信、随时定格时间的 2.5K 留影相机，以及一套完全开源、可复现的 **水彩原画生成 + 代码化配乐音效 + Unity / 原生 Metal 双端同核渲染与自动化验收** 工程体系。

### 画面预览

| 潮声 · 临港清晨 | 同频 · 苏州河露台 |
| :---: | :---: |
| ![潮声](Assets/Resources/Paintings/Estuary.png) | ![同频](Assets/Resources/Paintings/Balcony.png) |
| **两城 · 暴雨中的沪杭线** | **别的海 · 极光与未来** |
| ![两城](Assets/Resources/Paintings/Umbrella.png) | ![别的海](Assets/Resources/Paintings/Boreal.png) |

---

## 核心特性

- **双端同核渲染架构（Unity + Native .NET 8 / Metal）**：玩法模拟（`Core`）、逐帧 2D 三角网格绘制（`View`）与回归测试套件（`Checks`）采用纯 C# 零 Unity 依赖编写，同时被 Unity 6 与轻量级原生 `.NET 8 + Objective-C++/Metal` 宿主直接编译，实现毫秒级本地试玩与离屏取景验证。
- **水彩纸面着色器体系**：`Assets/Resources/Ink.shader`、`Page.shader` 与 `Native/Paper.metal` 像素级同构。所有水彩原画在显示空间（sRGB）混色，单次全屏纸面后处理实现水面波纹倒影、纤维晕染转场、干纸纹理及线性空间统一转换。
- **153 幅水彩画稿与透明精灵工程**：涵盖 `2.65:1` 超宽全景远景、`16:9` 叙事插画、`2:1` 三行可站立透明平台图集与 `4×2` 八格角色动画分镜，配套 C++ RGBA 像素扫描工具（`tools/cels.cpp`）校验画格间距、落脚线与接触点。
- **代码化原声音乐与混合 Foley 管线**：11 首原创章节配乐由 Python（`Music/Score.py`）编排 MIDI，经 FluidSynth + 自定义三频段卷积混响 + 乐句尾音无缝回卷（`Music/Render.py`）渲染，并通过 `Music/Audit.py` 强制执行 EBU R128 响度母带校验（`-14.7 LUFS` / `-1.8 dBTP` / `48 kHz` 立体声）；13 条多材质左右脚鞋音由单一无损干声（`Music/FlatSoles.flac`）经多相重采样与模态地板共振合成（`Music/Foley.py`）。
- **稳定 UV 的增量中文点阵图集**：`tools/font.sh` + `tools/font.cpp` 自动扫描源码中的全部中文台词，基于思源宋体（Noto Serif SC）增量追加新字形而不改变旧字形 UV。
- **64/64 多频段确定性全流程验收**：在 Unity 与原生 `.NET` 双端均通过 `24 / 30 / 45 / 60 / 75 / 90 / 120 / 144 Hz` × 普通/轻盈模式 × 全收集/零信件共 64 组完整路线回放，自动校验 37 句主线独白、18 封信件、3 个结局与旧存档兼容。
- **内置可复用 Agent Skills**：本仓库已将全套美术生成、音频管线与双端验证工作流沉淀为 3 个标准化开源 Skill，位于 [`.agents/skills/`](.agents/skills/)。

---

## 九章旅程与色彩设定

| 章节 | 远景意象 | 主墨色 | 随动作浮现的色彩 |
| --- | --- | --- | --- |
| 一 · 潮声 | 临港清晨，海堤与城市两端 | 靛青 | 雾蓝、淡橘 |
| 二 · 同频 | 千树的露台与苏州河 | 暮紫 | 珊瑚红 |
| 三 · 风起 | 龙华寺、东海大桥与海上风车 | 茄紫 | 朱砂、赭橙 |
| 四 · 栖居 | 罗山路的春日屋顶与小公寓 | 森绿 | 银杏黄 |
| 五 · 两城 | 暴雨中的沪杭高铁线 | 蓝黑 | 青绿、伞下金 |
| 六 · 花信 | 泉州红砖古厝与雨中簪花 | 胭脂紫 | 绯红、浅粉 |
| 七 · 灯夜 | 京都花见小路夏夜 | 靛紫 | 琥珀 |
| 八 · 纸鸢 | 想象中的海边草地与小狗 | 松青 | 黄绿、松石 |
| 九 · 别的海 | 远方极光与八十岁的餐桌 | 群青 | 翡翠、冰蓝 |

---

## 操作说明

| 操作 | 键盘 | 手柄 |
| --- | --- | --- |
| 走动、游泳、菜单选择 | 方向键 / `WASD` | 左摇杆 / 十字键 |
| 确认、回应金光 | `Enter` / `E` | `A` 确认，`X` 回应 |
| 跳跃、滑翔、踏花 | `Space`（学会后长按滑翔、空中再按踏花） | `A` |
| 展伞 | 按住 `S` 或 `Shift` | `B` / 右扳机 |
| 空旷处唤纸燕带路 | `E` | `X` |
| 展开刚拾到的信 / 打开旅册 | `Tab` | `Y` |
| 留影相机（2560 × 1440 PNG） | `Q`（`Space` 变焦，`E`/`Enter` 保存至 `~/Pictures/QRIS/`） | 按下右摇杆 |
| 暂停 / 返回 | `Esc` | 菜单键 / `B` |
| 回到最近落脚处 | `R` | 选择键 |
| 全屏 / 静音 | `F` / `M` | — |

- **辅助与舒适选项**：暂停菜单可开启「轻盈」模式（辅助跳跃、滑翔与撑伞）及「平稳」模式（减少动态镜头与环境晃动）。
- **存档与访客模式**：正式进度保存在 `~/Library/Application Support/Swallow Letters/QRIS/journey.dat`（附 `.prev` 自动备份）；运行独立应用时附加 `--args -qrisGuest` 可进入不读写存档的访客模式。

---

## 快速开始

### 环境依赖

| 运行方式 | 所需环境 |
| --- | --- |
| **方式 A：Unity 编辑器运行** | [Unity `6000.7.1f1`](ProjectSettings/ProjectVersion.txt)（含 URP 与 MacStandaloneSupport） |
| **方式 B：原生 .NET + Metal 试玩（无需 Unity）** | macOS 13+（Apple Silicon）、Xcode Command Line Tools、[.NET 8 SDK](https://dotnet.microsoft.com/) |
| **可选：音频 / 字体 / 预告重制** | Python 3（`numpy`, `scipy`, `soundfile`, `mido`）、`fluidsynth`、`ffmpeg` / `ffprobe`、`freetype2`、`libpng` |

### 方式 A：使用 Unity 打开

1. 克隆仓库：
   ```bash
   git clone https://github.com/ultralyj/QRIS.git
   cd QRIS
   ```
2. 使用 Unity Hub（版本 `6000.7.1f1`）打开仓库根目录。
3. 打开场景 `Assets/Scenes/QRIS.unity`，点击 **Play** 即可游玩（编辑器使用独立存档 `studio.dat`）。

### 方式 B：使用原生 .NET 8 + Metal 即时试玩（macOS Apple Silicon）

无需启动 Unity 编辑器，直接编译共享 `Core`/`View` C# 代码与原生 Metal 渲染库运行完整九章：

```bash
bash tools/dev.sh --playtest
# 或在 Finder 中直接双击 tools/试玩.command
```

> 试玩模式开放全部九章（按 `Tab` 打开旅册选章），使用内存旅册，退出即清空，不会覆盖正式存档。

---

## 开发、验证与打包命令

### 1. 原生快速回归与离屏验收

```bash
bash tools/dev.sh --edges            # 边界条件、急转、游泳、车厢与存档恢复测试
bash tools/dev.sh --journey matrix   # 64/64 多频段叙事路线全量验证
bash tools/dev.sh --screens          # 界面与旅册状态检查
bash tools/dev.sh --footsteps        # 多材质脚步声事件回归
bash tools/dev.sh --title rain       # 雨站共伞、双人步态与接触点离屏检查
bash tools/dev.sh --title rail       # 沪杭高铁进出站与轮轨对位检查
```

### 2. 美术精灵表、字体与音乐管线

```bash
# 测量 4x2 角色精灵表画格边距、轮廓高度与脚底/眼线坐标
bash tools/cels.sh InkRainWalk InkYangShelter

# 修改台词新增中文字符后，保持旧字形 UV 不变增量重建字体图集
bash tools/font.sh

# 从代码重新生成 MIDI、渲染 48 kHz 立体声母带并执行 EBU R128 响度审计
python3 Music/Score.py
python3 Music/Render.py
python3 Music/Audit.py

# 从无损鞋底干声重制 13 条多材质脚步声
python3 -c 'import sys; sys.path.insert(0, "Music"); import Foley; Foley.footfalls()'
```

### 3. Unity 命令行预检、构建与打包（macOS）

关闭 Unity 编辑器后在仓库根目录执行：

```bash
# 运行完整预检（资源、Alpha、Shader、中文字形、48kHz音频、InputSystem绑定、64/64路线）并构建签名 .app
bash tools/build.sh

# 打包签名应用压缩包、验证 .meta 完整性的源码包并生成 SHA256SUMS
bash tools/package.sh v0.2.2
```

> 本仓库仅托管源码与工程资源，构建产物（`Builds/`）与临时工作区（`.work/`）默认由 `.gitignore` 忽略。

---

## 仓库目录结构

```text
QRIS/
├── Assets/
│   ├── QRIS/
│   │   ├── Core/               # 纯 C# 确定性核心：物理、地形、事件、镜头、关卡与二进制存档
│   │   ├── View/               # 纯 C# 2D 网格批次绘制器：人物、雨伞、风效、场景与旅册 UI
│   │   ├── Unity/              # Unity 宿主桥接层：PaperRenderer、Soundstage、TravelerInput
│   │   └── Editor/             # 批处理预检 (Project.cs)、导入规则 (InkImport.cs) 与回放检查
│   ├── Resources/
│   │   ├── Paintings/          # 153 张水彩远景、过场插画与透明前景精灵表 (PNG)
│   │   ├── Sounds/             # 55 条 48 kHz 立体声配乐 (MP3) 与 Foley 音效 (WAV)
│   │   ├── Ink.shader          # 显示空间多配方水彩着色器 (HLSL/CG)
│   │   ├── Page.shader         # 全屏纸面、水面反射与纤维晕染后处理着色器
│   │   ├── Glyphs.txt          # 稳定 UV 中文点阵字形映射表
│   │   └── ReadingOrder.txt    # 由真实通关路线自动记录的章节纹理预读顺序
│   ├── Scenes/QRIS.unity       # 主游戏场景
│   └── StreamingAssets/Notices/# 开源字体与音源许可声明
├── Native/                     # 原生 .NET 8 + Objective-C++/Metal 双端宿主与离屏校样工具
├── Music/                      # 代码化作曲 (Score.py)、渲染母带 (Render.py)、Foley 与审计脚本
├── tools/                      # 构建 (build.sh)、打包 (package.sh)、字体/画格测量与试玩脚本
├── docs/                       # 叙事设定、全部画稿英文提示词归档、配乐审计与版本验收报告
├── .agents/skills/             # 3 个可直接复用的 AI Agent 开发与生成技巧 Skill
├── LICENSE                     # MIT 开源许可证
├── README.md                   # 中文主文档
├── README_EN.md                # 英文文档
└── CONTRIBUTING.md             # 贡献指南
```

---

## 可复用 Agent Skills

本仓库将 QRIS 创作过程中沉淀的核心生成技巧与工程验证工作流整理为 3 个独立 Skill（遵循 Progressive Disclosure 规范，包含完整提示词模板、DSP 参数配方与 CI 预检清单），可直接被兼容 `.agents/skills/` 的 AI Coding Agent 自动加载使用：

| Skill | 适用场景与核心内容 | 路径 |
| --- | --- | --- |
| **`watercolor-game-art-pipeline`** | 2D 水彩/国画风格游戏美术提示词工程（全景远景、叙事插画、3 行透明平台、模块化拱廊、4×2 八格角色表）、多轮去背/局部精修、C++ 画格像素测量及 sRGB-to-Linear 水彩 Shader 接入 | [`SKILL.md`](.agents/skills/watercolor-game-art-pipeline/SKILL.md) |
| **`procedural-game-audio-pipeline`** | Python/MIDI 符号化编曲、FluidSynth 干声 + 谐波空气弦乐 + 三频段卷积混响、无缝循环尾音回卷、单一干声多材质脚步 Foley 合成与自动化 EBU R128 响度母带质检 | [`SKILL.md`](.agents/skills/procedural-game-audio-pipeline/SKILL.md) |
| **`unity-native-dual-harness`** | Unity + 原生 .NET 8 / Metal 同核双端架构、稳定 UV 中文增量字库、多频段确定性回归矩阵（64/64 路线）、离屏视频/图集校样与 macOS 签名打包 CI 门禁 | [`SKILL.md`](.agents/skills/unity-native-dual-harness/SKILL.md) |

---

## 文档索引

- **叙事与设计**：[美术与叙事方向](docs/direction.md) · [九章完整旅册故事](docs/journey.md)
- **画稿与提示词归档**：[全景与过场原画提示词](docs/paintings.md) · [前景与落脚点画稿](docs/foreground-art.md) · [标题与雨中行程](docs/title-art.md) · [人物与双人同行分镜](docs/yang-art.md) · [v0.2.1 东海大桥画稿](docs/art-0.2.1.md) · [v0.2.2 共伞与鞋音](docs/art-0.2.2.md)
- **音乐与验收报告**：[配乐 EBU R128 响度检查](docs/score-audit.md) · [v0.2.0 工程验收](docs/release-0.2.md) · [v0.2.1 修改复测](docs/review-0.2.1.md) · [v0.2.2 试玩与交付验收](docs/review-0.2.2.md)

---

## 开源许可与第三方致谢

- 本项目源代码与文档基于 [MIT License](LICENSE) 开源。
- 字体使用 **Noto Serif SC（思源宋体）**，遵循 SIL Open Font License 1.1（见 [`Assets/StreamingAssets/Notices/OFL-NotoSerifSC.txt`](Assets/StreamingAssets/Notices/OFL-NotoSerifSC.txt)）。
- 配乐渲染音源使用 **MuseScore General Lite SoundFont**，遵循 MIT / CC0 / Public Domain 许可（见 [`Assets/StreamingAssets/Notices/MuseScore-General-Lite.txt`](Assets/StreamingAssets/Notices/MuseScore-General-Lite.txt)）。
