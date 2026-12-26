<div align="center">

<img alt="nwt-skin (NWT Theme Tool)" src="./assets/nwt-logo.svg" width="296" />

**Dark & Light Theme Skinning Utility for Windows NWT (内网通) 3.4.3045 — Auto-Backup & One-Click Restore**

[![Version](https://img.shields.io/badge/version-v1.0.15-111827?style=flat-square)](https://github.com/mousensei/nwt-skin/releases/tag/v1.0.15)
[![Target](https://img.shields.io/badge/target-NWT%203.4.3045-EA580C?style=flat-square)](#quick-start)
[![Platform](https://img.shields.io/badge/platform-Windows%2064--bit-2563EB?style=flat-square)](#development--testing)
[![Backup](https://img.shields.io/badge/safety-Auto--Backup%20%C2%B7%20Restore-059669?style=flat-square)](#backup--restore)

**[⬇️ Download v1.0.15 (ZIP)](https://github.com/mousensei/nwt-skin/releases/download/v1.0.15/nwt-skin-v1.0.15.zip)** · **[📋 Release Notes & SHA-256](https://github.com/mousensei/nwt-skin/releases/tag/v1.0.15)** · **[📦 All Releases](https://github.com/mousensei/nwt-skin/releases)** · **[简体中文 README](./README.md)**

</div>

> ⚠️ **Disclaimer**: Install Windows NWT 3.4.3045 first. This is an unofficial, unsigned community utility; the release archive contains only the skinning tool and documentation — **no NWT client binaries are included**. Ensure you have permission to modify resources on your device.

---

## Why nwt-skin?

| Pain Point | How nwt-skin Helps |
| --- | --- |
| Dated default UI with no dark mode for long workdays | Modern **Dark & Light themes** with refreshed layouts while keeping the familiar orange app icon |
| Manual resource edits risk breaking the client | Validates resources before writing, **auto-backs up** originals (`NwtUI-original-3045.zip`), rolls back on errors, and supports one-click restore |
| Default black chat font overrides white text in dark mode | Detects default black `CharColor` and switches it to white automatically, restoring black when switching back — without touching custom colors |
| Privacy concerns over chat data | **Touches UI assets only** — never reads or writes chat logs, contacts, or received files |

---

## What's New in v1.0.15

- The light theme adds a background layer to hide gray corners around the Downloads panel.
- A darker tab and a light divider make folders easier to recognize. The Open Folder icon has a thicker outline and keeps the same position and click area.
- You can upgrade directly from v1.0.14. Dark mode and stock resources are unchanged.

---

## Quick Start

### First-Time Setup

1. **Exit NWT completely**: Save drafts, wait for file transfers to finish, and quit NWT from the **system tray**.
2. **Launch the tool**: Extract `nwt-skin-v1.0.15.zip` and run `内网通换肤.exe`.
3. **Verify install folder**: If the path is empty or wrong, click **Select Folder** and pick `ShiYeLine.exe`.
4. **Apply a theme**: Optionally check desktop/Start Menu shortcuts, then click **Apply Dark Mode** or **Apply Light Mode**.
5. **Reopen NWT**: Once the status confirms completion, launch NWT again.

### Upgrading from an Older Version

- Keep your existing `NwtUI-original-3045.zip`, exit NWT from the tray, open v1.0.15, and **re-apply your current theme**. Any supplemented legacy backup is preserved as a `.bak` file with a random suffix.
- To downgrade, restore the original theme with v1.0.15 before running an older version. Older versions do not recognize the updated light theme panel and icons.

---

## Backup & Restore

- **UI Backup**: First run creates `NwtUI-original-3045.zip` next to `ShiYeLine.exe`. **Keep this file and do not share it across different machines.**
- **Font Color State**: Inspects `CharColor` in `%PUBLIC%\Nwt\cache\cfg\Option.xml` (may be shared across Windows users on the same PC). When changing default black, it saves only the original color in `NwtUI-CharColor-3045.txt` in the install folder. Keep this file and use v1.0.15+ to switch or restore.
- **Restore Original**: Quit NWT from the tray → open the tool → select **Restore Original** and click apply (also removes unmodified shortcuts created by this tool). **Restore the original UI before upgrading NWT.**

---

## Troubleshooting & Known Limits

| Issue | Resolution |
| --- | --- |
| Button shows "Waiting to exit" | Save drafts, finish transfers, and quit NWT from the tray icon — the tool resumes automatically |
| "Resources do not match 3.4.3045" | Writing was aborted safely. Verify the install path, client version, or prior third-party skin edits |
| "Original backup not found" | Restore the original UI using the previous skinning tool first, then re-apply |
| Legacy green shortcut icon remains | Check shortcut creation and re-apply the theme to refresh the icon |

> **Known Limits (v1.0.15)**: Messages with custom sender font colors may retain sender styling; rounded corners depend on native window clipping and menu sizes follow upstream; menu resources passed static checks while tray and chat-list context menus still need live verification.

---

## Development & Testing

### Build from Source

Requires **64-bit Windows** and **.NET Framework 4.x**. From the repo root in PowerShell:

```powershell
.\work\skin-share\Build.ps1
```

Outputs `outputs\内网通换肤工具\内网通换肤.exe` using in-repo diff assets (no client download needed; preserve raw bytes/line endings in asset files).

| File | Responsibility |
| --- | --- |
| [Window.cs](./work/skin-share/Window.cs) | Main UI and install directory detection |
| [Skin.cs](./work/skin-share/Skin.cs) | Validation, backup, patching, and error rollback |
| [Shortcuts.cs](./work/skin-share/Shortcuts.cs) | Desktop and Start Menu shortcut management |
| [CheckMenus.ps1](./work/skin-share/CheckMenus.ps1) | Read-only validation of menu commands, labels, and icons |
| [Prepare.cjs](./work/skin-share/Prepare.cjs) | Diff generator from baseline manifest and three snapshots |

### Automated Checks

> ⚠️ **Tests modify files. Always use an isolated copy — never point to a live NWT installation.**

1. Create an isolated `Nwt` directory (e.g., `C:\NwtTest\Nwt`), copy original `res` and `skin` folders into it, and create empty `fixture.test` and `ShiYeLine.exe` files.
2. Run from the repo root:

```powershell
.\work\skin-share\Build.ps1 -Test
.\work\skin-share\Checks.exe 'C:\NwtTest\Nwt'
```

[Checks.cs](./work/skin-share/Checks.cs) verifies shortcuts, validation, rollback, theme switching, group avatars/bubbles, font-color sync/restore, download panel layers, folder icons, corner radius, and full restore (`PASS` on success). Pass a trial-version fixture path as a second argument to test legacy upgrades.
