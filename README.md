# Tiny Combat Arena 简体中文汉化 Mod

本项目是为 Unity 飞行模拟游戏《Tiny Combat Arena》制作的民间非官方简体中文汉化包。

## ✨ 项目特性
- **底层文本全量汉化**：涵盖所有飞机图鉴、武器介绍、战术提示、战役简报、地图介绍及挂载预设（共计数十个 JSON 文件）。
- **字体渲染修复**：由于游戏原生不支持中文字库，本项目包含了一个基于 BepInEx 编写的 C# 插件，用于在运行时拦截并替换 TextMeshPro 字体，彻底解决中文显示为“方块”的问题。

## 🛠️ 开发环境与技术栈
- **运行框架**：BepInEx 5.4.21 (x64)
- **开发语言**：C# (基于 .NET Standard 2.1)
- **游戏引擎**：Unity 2023.2.22
- **文本格式**：JSON

## 📦 安装说明 (面向玩家)

1. **安装 BepInEx 框架**：
   - 下载 [BepInEx 5.4.x (x64)](https://github.com/BepInEx/BepInEx/releases) 解压包。
   - 将其中的所有文件解压到游戏根目录（与 `TinyCombatArena.exe` 同级）。
   - **重要：先启动一次游戏**，进入主菜单后退出。这一步是为了让 BepInEx 自动生成必要的框架文件夹（如 `BepInEx/plugins` 和 `BepInEx/config`）。

2. **安装字体与插件**：
   - 将 `Release/chinese.ttf` 放到游戏根目录（与 `.exe` 同级）。
   - 将 `Release/TCA_ChineseMod.dll` 放到刚才生成的 `BepInEx/plugins` 文件夹中。

3. **安装文本汉化数据**：
   - 将 `Release/Mods` 文件夹整个移动到游戏根目录（确保路径为 `游戏根目录/Mods/ChineseTranslation/Data/...`）。

4. **启动游戏**：
   - 双击运行游戏，进入图鉴或任务界面查看中文效果。

## 💻 如何自行编译源码

如果你修改了 C# 插件代码，或者想自己重新打包：

1. 确保电脑已安装 `.NET SDK`（推荐 .NET 8.0）。
2. 克隆本仓库，进入 `src/TCA_ChineseMod` 目录。
3. 修改 `TCA_ChineseMod.csproj` 中的 `<HintPath>` 路径，使其指向你本地的游戏目录（用于引用 `UnityEngine.dll` 和 `TextMeshPro.dll`）。
4. 在终端运行 `dotnet build`。
5. 编译生成的 `.dll` 将在 `bin/Debug/netstandard2.1/` 目录下。

## ⚠️ 声明
- 本汉化包完全免费，仅供学习与交流使用，**严禁用于任何商业用途**。
- 游戏版权归原作者 `Stage Clear Studios` 所有。
- 如果游戏官方在未来更新了官方中文，请支持官方版本。

## 👨‍💻 作者
- GitHub: [SUcomputer-Mod](https://github.com/SUcomputer-Mod)**
