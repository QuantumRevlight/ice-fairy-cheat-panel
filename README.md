# 东方冰之勇者记 · 单机作弊面板

非官方 BepInEx 插件，为 Steam 版《东方冰之勇者记》提供一个游戏内作弊面板。

本项目**不包含**游戏本体、游戏 DLL、反编译代码、存档或美术资源；使用前需要自备正版游戏。

> 仅用于单机娱乐。请勿用于联机、排行榜或影响他人的场景。
> 使用前请备份存档；游戏更新后插件可能失效。

## 功能

- 无敌模式：拦截玩家受击，不会掉血
- 回满血 / 补满能量
- 无限能量：冲刺、飞行等消耗后自动补满
- 无限符卡：Q/E 技能无冷却、不消耗次数/等级/局内代币
- 局内代币 +1000 / +10000 / 补到 999999
- 等级拉满
- 秒杀：每次命中 Boss 造成 9999 万伤害
- 伤害倍率：1x ~ 50x
- 击杀当前 Boss
- 保存进度（Save1 / Save2 / Save4）

## 快捷键

| 按键 | 功能 |
|---|---|
| `F8` | 显示 / 隐藏面板 |
| `F1` | 无敌模式 |
| `F2` | 无限能量 |
| `F3` | 无限符卡 |
| `F4` | 秒杀 |
| `F5` | 回满血 |
| `F6` | 局内代币 +1000 |
| `F7` | 等级拉满 |
| `F9` | 保存进度 |
| `Home` | 重置面板位置 |

面板打开时，游戏本体的输入会被暂时拦截，防止点击面板时角色同时移动或射击；关闭面板（F8）后立即恢复。

## 环境要求

- Windows
- Steam 版《东方冰之勇者记》
- 游戏为 Unity 6 / Mono 版本（当前适配 2026-07-19 构建）
- [BepInEx 5.4.23.6 x64](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)

## 安装

1. 下载 BepInEx 5.4.23.6 x64 压缩包。
2. 解压到游戏根目录，也就是 `Touhou Hero of Ice Fairy.exe` 所在目录。
3. 先启动一次游戏，确认 BepInEx 能正常加载，并生成 `BepInEx\plugins` 文件夹。
4. 从本仓库的 **Releases** 下载 `IceFairyCheatPanel.dll`。
5. 把 DLL 放进：

   ```text
   游戏根目录\BepInEx\plugins\IceFairyCheatPanel.dll
   ```

6. 启动游戏，按 `F8` 打开面板。

> 本仓库的 Release 只提供插件 DLL，不提供 BepInEx 本体。请从 BepInEx 官方 Release 下载。

## 从源码构建

需要：

- Windows
- .NET Framework 4.8 的 `csc.exe`
- 已安装 BepInEx 5.4.23.6 x64 的游戏目录

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\build.ps1 `
  -GameDir "D:\SteamLibrary\steamapps\common\东方冰之勇者记 ~ Touhou Hero of Ice Fairy"
```

编译结果在：

```text
build\BepInEx\plugins\IceFairyCheatPanel.dll
```

加 `-Install` 可以直接复制到游戏目录：

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\build.ps1 `
  -GameDir "你的游戏目录" -Install
```

## 已知问题

- 极少数情况下，点击面板后游戏画面可能出现一个模糊的“0”残影；目前不影响面板功能。
- 面板打开时角色不能移动或射击，这是为了避免鼠标点击穿透到游戏。
- 游戏更新后，方法签名可能变化，插件可能无法加载或部分功能失效。

## 卸载

关闭游戏，删除：

```text
BepInEx\plugins\IceFairyCheatPanel.dll
```

如果不再需要 BepInEx，再按 BepInEx 官方说明删除加载器和 `BepInEx` 文件夹即可。

## 版权与许可

- 本仓库中由作者编写的插件源码使用 **MIT License**。
- BepInEx、HarmonyX、UnityDoorstop 等第三方组件遵循各自的许可证，详见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。
- 本项目与《东方冰之勇者记》的开发商、发行商及 Steam 无关。
- 本项目不包含游戏本体、游戏 DLL、反编译代码或游戏美术资源。
