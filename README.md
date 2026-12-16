# 内网通换肤工具

给已安装 **Windows 版内网通 3.4.3045** 的电脑切换深色或浅色界面。保留原版橙色「通」图标，消息、群聊和文件传输继续使用原客户端。

**[下载 1.6.4 换肤包](https://github.com/mousensei/nwt-skin/releases/tag/v1.6.4)**　·　[查看全部版本](https://github.com/mousensei/nwt-skin/releases)

这是非官方外观工具，不含内网通主程序。安装包未做数字签名。仅在有权使用相应资源的设备上使用。

## 使用

1. 在发布页的 Assets 中下载 `nwt-skin-v1.6.4.zip` 并解压，双击「内网通换肤.exe」。
2. 核对安装位置。若未自动识别，点击「选择目录」，选中原版 `ShiYeLine.exe`。
3. 保存聊天草稿，等文件传完，从系统托盘退出内网通。
4. 选择深色或浅色，按需勾选创建快捷方式，点击应用。完成后重新启动内网通。

首次换肤时，工具在原版程序所在目录创建 `NwtUI-original-3045.zip`，只备份需要替换的界面资源。请保留本机备份，避免在不同电脑间混用。换肤不读写聊天记录、联系人数据库和接收文件。

## 恢复与兼容性

- **恢复原版**　完全退出内网通，再打开工具选择「恢复原版」。浅色模式仍使用新版布局。
- **从 1.6.3 升级**　保留创建快捷方式的勾选，可将工具创建的绿色快捷方式改回原版图标。
- **资源不匹配**　工具会停止写入。请先核对安装路径、版本和原版备份。原客户端升级前建议恢复原版。
- **右键菜单**　1.6.4 保留了原版的窗口配置和部分菜单资源。菜单资源已做静态检查，最终组合的托盘和会话右键弹出效果尚未完成实机复测。

## 从源码构建

使用 Windows 和 .NET Framework 4.x。在仓库根目录运行 PowerShell 命令。

```powershell
.\work\skin-share\Build.ps1
```

输出位于 `outputs\内网通换肤工具\内网通换肤.exe`。构建使用仓库内的资源差异文件，无需下载原版程序。Git 会按原始字节检出资源文件，请勿对它们做换行转换。

| 文件 | 用途 |
| --- | --- |
| [Window.cs](work/skin-share/Window.cs) | 换肤界面和安装目录识别 |
| [Skin.cs](work/skin-share/Skin.cs) | 资源校验、备份、替换与失败回退 |
| [Shortcuts.cs](work/skin-share/Shortcuts.cs) | 当前用户桌面和开始菜单的快捷方式 |
| [CheckMenus.ps1](work/skin-share/CheckMenus.ps1) | 只读校验菜单命令、标签及图标引用 |
| [Prepare.cjs](work/skin-share/Prepare.cjs) | 维护者从基准清单和三套资源快照生成差异数据 |

## 测试

`Build.ps1 -Test` 会生成 `work\skin-share\Checks.exe`。在独立测试目录中放入原版 `res`、`skin` 的副本，并新建空文件 `fixture.test` 和零字节的 `ShiYeLine.exe`。将该目录路径作为第一个参数传给测试程序。可选的第二个参数为带原版界面备份的 1.6.3 测试副本，也需要测试标记。请勿使用真实安装目录运行写入测试。

