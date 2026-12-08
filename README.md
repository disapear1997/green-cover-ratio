# Ratio of Green Cover

[English](README.md) | [繁體中文](README.zh-TW.md)

A small Windows desktop tool (WPF, .NET 6) that estimates the **green cover ratio** of whatever is on your screen. Open a satellite or aerial map (for example in a web map), and the app highlights vegetation pixels with a semi-transparent green overlay and shows the percentage of the screen that is green.

![Green cover overlay](picture/green_cover.png)

![Green cover value](picture/value.png)

## Features

- Captures the primary screen once per second and recalculates the green cover ratio automatically.
- Draws a full-screen, click-through, semi-transparent overlay that marks detected vegetation in green, so you can keep using the map underneath.
- Shows the result (`綠覆率：xx.xx%`) in the main window; click the left button to refresh immediately.

## How it works

For every pixel of the captured screen, the app computes a simple green index from the red (R) and green (G) channels:

```
ratio = (G - R) / (G + R)
```

A pixel with `ratio > 0.2` is counted as vegetation. The green cover ratio is:

```
green cover (%) = vegetation pixels / total pixels × 100
```

## Requirements

- Windows 10 / 11
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (or a later SDK that can build `net6.0-windows`)
- Visual Studio 2022 (optional, for editing and debugging)

## Build and run

With Visual Studio: open `Ratio_of_green_cover.sln` and press **F5**.

With the command line:

```powershell
git clone https://github.com/disapear1997/green-cover-ratio.git
cd green-cover-ratio
dotnet run
```

## Usage

1. Open a satellite / aerial image or map on your **primary** monitor and fill the screen with the area you want to measure.
2. Start the app. A transparent overlay covers the whole screen and vegetation is highlighted in green.
3. Read the green cover percentage in the right half of the main window. It updates every second; click the left button to update right away.
4. Close the main window to exit.

## Notes and limitations

- Only the primary monitor is analyzed. Display scaling other than 100% may cause the overlay to be offset.
- The whole screen is counted, including the app's own window, browser UI and map labels; make the map fill as much of the screen as possible for a more accurate value.
- The `0.2` threshold is a simple heuristic. Dark shadows, green roofs, green paint or sports fields may be counted as vegetation, and dry or dark vegetation may be missed.
- The result is a rough screen-based estimate, not a survey-grade measurement.

## Project structure

```
Ratio_of_green_cover/
├─ App.xaml / App.xaml.cs           Application entry
├─ MainWindow.xaml / .cs            Main window, timer loop and result display
├─ UI/View/TransparentMask.xaml/.cs Full-screen overlay, screen capture and green analysis
├─ picture/                         Screenshots used in this README
└─ Ratio_of_green_cover.sln / .csproj
```
