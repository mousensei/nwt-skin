# 内网通换肤工具

给 **Windows 版内网通 3.4.3045** 换上深色或浅色主题，保留原版橙色「通」图标。首次换肤时，工具会自动备份原版界面，方便日后恢复。

**[下载 v1.0.0 换肤包（ZIP）](https://github.com/mousensei/nwt-skin/releases/download/v1.0.0/nwt-skin-v1.0.0.zip)** · [查看版本说明和校验值](https://github.com/mousensei/nwt-skin/releases/tag/v1.0.0) · [全部版本](https://github.com/mousensei/nwt-skin/releases)

> 请先安装对应版本的内网通。此工具为非官方项目，未做数字签名，压缩包内不含内网通客户端。请确保你有权在当前设备上使用相关资源。

## 第一次换肤

1. **退出内网通。** 保存聊天草稿，等文件传输完成后，从系统托盘退出内网通。
2. **打开工具。** 解压 `nwt-skin-v1.0.0.zip`，双击 `内网通换肤.exe`。
3. **确认安装目录。** 如果路径为空或有误，点击「选择目录」，选中内网通安装目录里的 `ShiYeLine.exe`。
4. **选择主题。** 深色和浅色都采用新版布局。按需勾选「在桌面和开始菜单创建快捷方式」，再点击「应用深色模式」或「应用浅色模式」。
5. **重新打开内网通。** 等工具提示界面已就绪后，从原来的入口或新建的快捷方式启动内网通。

消息和文件传输仍由原客户端处理。换肤工具不读写聊天记录、联系人数据库或已接收的文件。

## 备份与恢复

首次换肤时，工具会在 `ShiYeLine.exe` 所在目录创建 `NwtUI-original-3045.zip`，只备份需要替换的界面资源。**请保留这份备份，不要与其他电脑混用。**

要换回原来的布局和配色，请从系统托盘退出内网通，打开换肤工具，选中「恢复原版」并点击右下角的同名按钮。工具也会移除由它创建且未经改动的快捷方式。**升级内网通前，建议先恢复原版。**

## 常见问题

| 遇到的情况 | 处理方法 |
| --- | --- |
| 提示「与 3.4.3045 资源不匹配」 | 工具已停止写入。请核对安装目录和客户端版本，检查是否用其他工具改过皮肤。 |
| 提示「找不到原版备份」 | 请先用上次换肤的工具恢复原版，再重新换肤。 |
| 从试用版升级后，快捷方式仍是绿色图标 | 勾选「在桌面和开始菜单创建快捷方式」并重新应用主题，即可更新试用版创建的快捷方式图标。 |

**v1.0.0 已知限制**　此版本沿用原版窗口配置和部分菜单资源。菜单资源已通过静态检查，系统托盘和会话列表的右键菜单仍待实机复测。

## 开发与测试

<details>
<summary>从源码构建</summary>

构建需要 64 位 Windows 和 .NET Framework 4.x。请在仓库根目录打开 PowerShell，运行以下命令。

```powershell
.\work\skin-share\Build.ps1
```

生成的程序位于 `outputs\内网通换肤工具\内网通换肤.exe`。构建使用仓库内的资源差异文件，无需下载原版客户端。请保留资源文件的原始字节，避免转换换行符。

| 文件 | 用途 |
| --- | --- |
| [Window.cs](work/skin-share/Window.cs) | 显示换肤界面，识别安装目录 |
| [Skin.cs](work/skin-share/Skin.cs) | 校验、备份和替换界面资源，写入失败时尝试回退 |
| [Shortcuts.cs](work/skin-share/Shortcuts.cs) | 管理当前用户的桌面和开始菜单快捷方式 |
| [CheckMenus.ps1](work/skin-share/CheckMenus.ps1) | 以只读方式检查菜单命令、标签和图标引用 |
| [Prepare.cjs](work/skin-share/Prepare.cjs) | 根据基准清单和三套资源快照生成差异数据 |

</details>

<details>
<summary>运行换肤与恢复测试</summary>

**测试会改写文件。请使用独立的测试目录，切勿指向真实安装目录。**

1. 在空的测试目录下新建 `Nwt` 子目录，例如 `C:\NwtTest\Nwt`。
2. 将原版的 `res` 和 `skin` 文件夹复制到 `Nwt` 下，并在其中新建两个空文件 `fixture.test` 和 `ShiYeLine.exe`。
3. 在仓库根目录运行以下命令，将示例路径替换为测试副本的实际路径。

```powershell
.\work\skin-share\Build.ps1 -Test
.\work\skin-share\Checks.exe 'C:\NwtTest\Nwt'
```

[Checks.cs](work/skin-share/Checks.cs) 会检查快捷方式、资源校验、失败回退、主题切换和原版恢复。全部通过后会输出 `PASS`。

如需测试从早期试用版升级，可将试用版测试副本的路径作为第二个参数。该副本也需包含 `fixture.test` 和对应的原版界面备份。

</details>
