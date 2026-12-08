# 綠覆率計算工具 Ratio of Green Cover

[English](README.md) | [繁體中文](README.zh-TW.md)

一個 Windows 桌面小工具（WPF、.NET 6），用來估算**螢幕畫面中的綠覆率**。打開衛星圖或航照圖（例如網頁地圖），程式會以半透明綠色標示出植被像素，並顯示綠色區域佔整個螢幕的百分比。

![綠覆範圍標示](picture/green_cover.png)

![綠覆率數值](picture/value.png)

## 功能

- 每秒擷取一次主螢幕畫面，自動重新計算綠覆率。
- 顯示全螢幕、可點擊穿透的半透明遮罩，把偵測到的植被標成綠色，底下的地圖仍可正常操作。
- 主視窗顯示結果（`綠覆率：xx.xx%`）；按左側按鈕可立即更新。

## 計算原理

對擷取畫面的每個像素，以紅（R）、綠（G）通道計算簡易綠度指標：

```
ratio = (G - R) / (G + R)
```

`ratio > 0.2` 的像素視為植被。綠覆率計算方式：

```
綠覆率 (%) = 植被像素數 / 總像素數 × 100
```

## 系統需求

- Windows 10 / 11
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)（或可編譯 `net6.0-windows` 的更新版 SDK）
- Visual Studio 2022（選用，方便編輯與除錯）

## 建置與執行

使用 Visual Studio：開啟 `Ratio_of_green_cover.sln`，按 **F5**。

使用命令列：

```powershell
git clone https://github.com/disapear1997/green-cover-ratio.git
cd green-cover-ratio
dotnet run
```

## 使用方式

1. 在**主螢幕**上開啟衛星圖／航照圖，讓要計算的範圍填滿畫面。
2. 啟動程式，透明遮罩會覆蓋整個螢幕，植被以綠色標示。
3. 主視窗右半邊顯示綠覆率百分比，每秒自動更新；按左側按鈕可立即更新。
4. 關閉主視窗即結束程式。

## 注意事項與限制

- 只分析主螢幕。若 Windows 顯示縮放不是 100%，遮罩位置可能會偏移。
- 計算範圍是整個螢幕，包含本程式視窗、瀏覽器介面與地圖標籤；地圖盡量填滿畫面，數值會比較準確。
- 門檻值 `0.2` 為簡易經驗值。陰影、綠色屋頂、綠色油漆或運動場可能被誤判為植被；枯黃或較暗的植被可能被漏判。
- 結果是依螢幕畫面的粗略估算，不能取代正式測量。

## 專案結構

```
Ratio_of_green_cover/
├─ App.xaml / App.xaml.cs           程式進入點
├─ MainWindow.xaml / .cs            主視窗、定時更新與結果顯示
├─ UI/View/TransparentMask.xaml/.cs 全螢幕遮罩、螢幕擷取與綠度分析
├─ picture/                         README 使用的截圖
└─ Ratio_of_green_cover.sln / .csproj
```
