# Contributing to QRIS / 参与贡献

感谢你对 **QRIS（风从海上来）** 的关注！在提交 Pull Request 之前，请先阅读以下工程规范与验证要求。  
Thank you for your interest in **QRIS**! Please review these architectural invariants and verification checks before opening a Pull Request.

---

## 1. Architecture Invariants / 架构约定

- **Keep `Core` and `View` Unity-free**：`Assets/QRIS/Core/`、`Assets/QRIS/View/` 和 `Assets/QRIS/Editor/Checks/` 必须保持纯 C#（`LangVersion 9.0`），不得引入 `UnityEngine` 命名空间，确保 `Native/QRIS.csproj` 可直接双端编译。
- **Keep shaders in parity**：修改 `Assets/Resources/Ink.shader` 或 `Assets/Resources/Page.shader` 时，请同步更新 `Native/Paper.metal`，保持 Unity 与原生 Metal 渲染一致。
- **Preserve `.meta` files**：新增或移动 `Assets/` 下任何资源时，务必连同对应的 `.meta` 文件一起提交。

---

## 2. Asset & Content Rules / 资源与内容规范

- **Dialogue & CJK Text**：如果在 `Assets/QRIS/` 中新增了中文字符，请运行 `bash tools/font.sh` 增量更新 `Assets/Resources/Paintings/Glyphs.png` 与 `Assets/Resources/Glyphs.txt`（该脚本会自动保留既有字形 UV 不变）。
- **Paintings & Sprite Sheets**：透明原画请保留真实 Alpha 通道并遵守 [`watercolor-game-art-pipeline`](.agents/skills/watercolor-game-art-pipeline/SKILL.md)；4×2 角色精灵表请使用 `bash tools/cels.sh <Name>` 核对画格边距与注册坐标。
- **Audio & Music**：新增或修改配乐/音效后，请确保文件为 `48 kHz` 双声道并通过 `python3 Music/Audit.py` 响度检查（详见 [`procedural-game-audio-pipeline`](.agents/skills/procedural-game-audio-pipeline/SKILL.md)）。

---

## 3. Required Checks Before PR / 提交前必跑检查

```bash
# Native fast verification (macOS Apple Silicon + .NET 8)
bash tools/dev.sh --edges
bash tools/dev.sh --journey matrix
bash tools/dev.sh --screens
```

如涉及场景、纹理、Shader、音频或输入绑定改动，请额外在关闭 Unity 编辑器的状态下运行批处理预检：

```bash
unity run "$PWD" --timeout 900 --no-tail --format json -- -executeMethod Qris.Editor.Project.Prepare
```
