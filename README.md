# TextAdvance（繁中服移植版）

加快任務進度：自動推進對話、接受與完成任務，並確認跳過過場動畫。

這是 [NightmareXIV/TextAdvance](https://github.com/NightmareXIV/TextAdvance) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 自動推進對話字幕
- 自動接受與完成任務
- 自動確認跳過過場動畫
- 標示任務目標位置

## 搭配的插件

| 插件 | 用途 | 必要 |
|---|---|---|
| [vnavmesh](https://github.com/lilasrepo/ffxiv_navmesh) | `/at mtq` 等自動移動功能 | 否 |

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **TextAdvance** 並安裝。

## 使用方式

輸入 `/at` 開啟或關閉功能，輸入 `/at c` 開啟設定。

| 指令 | 說明 |
|---|---|
| `/at` | 切換啟用或停用 |
| `/at y` | 啟用 |
| `/at n` | 停用 |
| `/at c` | 開啟設定 |
| `/at g` | 開關任務目標標記 |
| `/at mtq` | 移動到可用的任務地點 |
| `/at mtf` | 移動到地圖旗標 |
| `/at mtqstop` | 取消移動 |

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV
- 原始 repo：[NightmareXIV/TextAdvance](https://github.com/NightmareXIV/TextAdvance)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [NightmareXIV/TextAdvance](https://github.com/NightmareXIV/TextAdvance) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
