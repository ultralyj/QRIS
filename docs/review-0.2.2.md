# 风从海上来 · v0.2.2 试玩记录

2026 年 12 月 23 日 · Mac 本机

[打开画面和脚步声对照](../.work/v022/对照.html) · [双击试玩](../tools/试玩.command) · [查看人物画稿和鞋音素材](art-0.2.2.md)

第三章从龙华寺走起。第五章乘高铁到虹桥，在雨棚边按住 S 或 Shift 撑伞，遇到 LYJ 后向两边走，再到桥头按 E。想试折返，可以在两人会合后向左走回列车。

双击 `tools/试玩.command` 从当前源码进入试玩。按 Tab 打开旅册，上下选章，按两次回车进入。试玩使用独立的内存旅册，退出即清空。手动保存的照片仍会写入图片目录。原来的 `Builds/QRIS.app` 是 v0.2.0。

## 画面对照

对照页有 37 组画面。按 V 原位切换 v0.2.1 和 v0.2.2，用方向键切换主题和取景，点击图片可以放大。页面内嵌 62 张不同的离屏截图和 9 组声音，可断网使用。页面照片使用 JPEG，测量使用原始画格、PNG 与渲染坐标。部分近景是检查用的放大机位，游戏留影可放到 2.25 倍。

| 反馈 | 修改与复测 |
| --- | --- |
| 鞋底阴影 | 颜色和宽度随地面变化，沿坡道起伏，在断边消退。小狗按爪子单独定位。双脚离地、游泳、落座和轻薄发光的台面上收起投影。覆盖九章 127 块实体台面、16 种地面，共 1,476 次调用、35,363 项断言。[坡道与断边](../.work/v022/shadow/terrain.png) · [不同地面](../.work/v022/shadow/surfaces.png) · [隐去阴影](../.work/v022/shadow/no-shadow.png) |
| 龙华寺 | 用原画石板接住柱脚，三处门洞前露出踏面，纹理延续至两侧石台的斜角。寺前跑动时两人适当拉开步距，许愿站位不变。616 帧行走、停步、折返的镜头和行走轨迹保持一致。1,126 组双人步态测量没有轮廓重叠。[门楼](../.work/v022/temple/after/reference.png) · [近景](../.work/v022/temple/after/lens-817.png) · [步态记录](../.work/v022/temple/detail-new/clearance.log) |
| 高铁站 | 两个站台的端部增加弧形包边、铆接梁托和支座。柱脚和长椅让开车门，站牌出画后端部仍能完整显示。站台与车内行走高度保持 626。1,176 组取景中包边与支座的最大对位误差低于 0.002 像素。两站进出、车内跳跃、四级台阶及九个旧档通过。[原机位](../.work/v022/final/.work/title/eastReference.png) · [空站](../.work/v022/final/.work/title/eastEmpty.png) · [几何检查](../.work/v022/station/geometry.log) · [往返测试](../.work/v022/logs/rail.txt) |
| 搀扶 | LYJ 奔跑时回头看她，一手相握，一手托住她的小臂。转身时交换位置，回车厢收伞后仍一起走，桥头按 E 后双手捧住她的手。2,253 次手位检查中，掌心标记相距最多 0.87 个世界像素。876 次搀扶跑姿检查中，托住衣袖的掌心距袖口标记最多 2.44 个世界像素。12 种跑姿组合的鞋底掩膜未重叠。[左行](../.work/v022/shadow/after/assist-left.png) · [右行](../.work/v022/shadow/after/assist-right.png) · [车厢](../.work/v022/final/.work/title/train-pair.png) · [雨中回归](../.work/v022/logs/rain.txt) |
| 脚步 | 现有六组左右脚和一条硬地落地声。光桥、木板、石板、草地、湿站台、雪地各有音色。进车厢改用干地鞋音。22 组输入、6 次跳跃的对照中，保留了原来 62 次触地的时刻，去掉了每次落地 50 毫秒后的重复声。[新旧对照](../.work/v022/对照.html#sound) · [原始事件](../.work/v022/foot/old.tsv) · [当前事件](../.work/v022/final/.work/tests/steps.tsv) |

## 声音怎么听

点击对照页右上角「试听脚步」，可以分别听两个版本。每组来自相同输入下实际发给声音系统的事件，按记录的时刻、音量和变速参数离线重放。单独试听统一放大到 5.3 倍，方便比较。最后一项「配乐中」用同段配乐和环境声按默认比例混合。该试听没有录制系统输出，不同设备的扬声器与实时变速算法会影响听感。

光桥的单步累计达到 99% 声能的时间从 155.06 毫秒缩短到左脚 69.96、右脚 83.15 毫秒。所有新鞋音均为 48 kHz 双声道，脚步处理脚本能逐字节重现 13 条声音。其余 42 条游戏声音保持原样。[测量表](../.work/v022/sound/timing.tsv) · [Mac 音频解码](../.work/v022/sound/av.log) · [事件比较](../.work/v022/sound/check.log)

## 整体检查

- [原生离屏测试](../.work/v022/logs/suite.log) 和 [Unity 编辑器批处理](../.work/v022/shared/prepare.log) 均通过 64/64 组叙事路线，覆盖零信件与十八封信、37 句台词及三个结局。普通、轻盈都跑完九章，每章两封信和存档恢复通过。Unity 6000.7.1f1 载入 153 张贴图和 55 条双声道音频。
- 暴雨中左右各八相位，两人的头部均在伞面覆盖内。11,856 组姿势的手臂网格未发现越界和翻折。[位置检查](../.work/v022/care/contacts.log) · [网格检查](../.work/v022/care/mesh.log)
- 原生菜单、九章重访、留影、失焦与读档测试通过。另在 WebKit 中静音播放全部 18 段试听，确认切换时前一段停止，图片随版本切换。[边界检查](../.work/v022/logs/edges.txt) · [界面检查](../.work/v022/logs/screens.txt) · [桌面与窄屏布局](../.work/v022/compare/inspection.log) · [试听控件](../.work/v022/compare/playback.log)
- 试玩阶段使用原生增量编译、离屏取景和 Unity 编辑器检查。正式进度及备份的 SHA-256 与修改前一致，原交付物的时间和大小保持不变。

## Mac 交付与启动检查

[独立应用](../Builds/v0.2.2/QRIS.app) · [拖拽安装包](../Builds/v0.2.2/QRIS-v0.2.2-macOS.dmg) · [安装窗口示意](../.work/v022/release/demo.png)

Unity 6000.7.1f1 在打包前再次通过 64/64 组路线检查。应用包含共伞时的发梢修正，版本号为 0.2.2，适用于 Apple 芯片和 macOS 12 及以上。应用采用本机临时签名，未做 Apple 发行公证。

磁盘映像已通过校验。只读挂载后，确认「应用程序」链接指向 `/Applications`，映像内应用和独立应用逐文件一致。拷贝到临时目录并弹出磁盘后，[安装副本](../.work/v022/release/installed.log)和[独立应用](../.work/v022/release/direct.log)均通过严格签名检查，分别以访客模式打开窗口并完成 Metal 初始化。请求退出时 Unity 日志有线程提前回收提示，两个测试进程均正常结束。存档和备份的校验值保持不变。

DMG 共 519,306,752 字节，SHA-256 为 `01fb9445806e8633208848f34c25e1509e49f433f982a806176c3575127b5802`。

## 复查

在仓库根目录执行。下面的命令只运行对应的测试。Unity 编辑器检查需要在工程未被其他编辑器占用时运行。

```sh
bash tools/dev.sh --footsteps
bash tools/dev.sh --title rain
bash tools/dev.sh --title rail
bash tools/dev.sh --edges
bash tools/dev.sh --test all
bash tools/dev.sh --test all easy
bash tools/dev.sh --journey matrix
source "$HOME/.unity/env"
unity run "$PWD" --timeout 900 --no-tail --log-file "$PWD/.work/prepare-022.log" --format json -- -executeMethod Qris.Editor.Project.Prepare
```

本机保留 v0.2.1 基线及对照脚本，完整测试材料位于 `.work/v022/`。可运行 `bash .work/v022/final-check.sh` 重跑原生回归，用 `bash .work/v022/shadow/rerun.sh` 刷新接触影机位。Unity CLI 的检查流程参考了 `build-run-test.md`、`diagnostics-maintenance.md` 和 `integration-advanced.md`。
