# StretchHelper

A guided stretching companion app built with .NET MAUI. Users select a muscle group, perform a timed stretch, and earn points for completing each session. Progress is tracked daily, weekly, and monthly. Progress is visualized on an interactive color-coded body model that shifts from red (no activity) through yellow to green (goal met). This provides immediate, visual feedback to users in an effort to encourage more stretching.

## Features

- **Interactive SVG body model** — tap any muscle on the human body diagram to view its progress or jump straight to a stretch
- **Timed stretch sessions** — countdown timer with automatic left/right phase transitions for bilateral muscle groups
- **Progress heat-map** — per-muscle group color interpolation (red → yellow → green) across daily, weekly, and monthly periods
- **Persistent storage** — progress survives app restarts via a local SQLite database
- **Daily cap enforcement** — weekly and monthly totals cannot advance faster than the daily cap allows
- **Drill-down feedback view** — dedicated summary screen showing all three time periods at a glance, with per-muscle group popups for detail

## Tech Stack

| Layer | Technology |
| Language | C# (.NET 8), XAML |
| Framework | .NET MAUI |
| Database | SQLite (`sqlite-net-pcl`) |
| UI Add-on | CommunityToolkit.Maui (Popups) |
| IDE | Microsoft Visual Studio Enterprise 2022 |
| Platform | Windows (primary); Android, iOS, macCatalyst targets available |

## Project Structure

```
StretchHelper/
├── Classes/
│   ├── Body.cs              # Singleton domain model; color interpolation, progress calculations
│   ├── MuscleGroup.cs       # Per-muscle point counters with daily cap enforcement
│   └── StretchNavData.cs    # Navigation parameter bag
├── Data/
│   └── PointsDatabase.cs    # SQLite async wrapper
├── Views/
│   ├── Model.xaml/.cs       # Reusable SVG body WebView; JS injection for tap events
│   └── DraggableBubble.xaml/.cs
├── MainPage.xaml/.cs        # Home screen with SVG body model
├── StretchList.xaml/.cs     # Browse and select stretches
├── StretchPerformance.xaml/.cs  # Countdown timer and point award logic
├── FeedbackMain.xaml/.cs    # Daily/weekly/monthly summary with three body models
├── FeedbackDetailed.xaml/.cs    # Tappable body with per-muscle popup detail
├── MusclePopup.xaml/.cs     # CommunityToolkit popup showing muscle progress
├── MauiProgram.cs           # App bootstrap and DI registrations
└── AppShell.xaml/.cs        # Shell navigation root
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- .NET MAUI workload: `dotnet workload install maui`
- Visual Studio 2022 (17.8+) with the MAUI workload, or `dotnet` CLI

### Run on Windows

```bash
dotnet build StretchHelper/StretchHelper.csproj -f net8.0-windows10.0.19041.0
dotnet run --project StretchHelper/StretchHelper.csproj -f net8.0-windows10.0.19041.0
```

Or open `StretchHelper.sln` in Visual Studio and press **F5**.

## How It Works

1. **Home** — the main screen displays the SVG body model. Points earned color each muscle group.
2. **Stretch List** — browse muscle groups and select one to begin a stretch session.
3. **Stretch Performance** — a countdown timer guides the stretch. Bilateral muscles automatically transition from left to right. Completing a session awards points.
4. **Feedback** — the feedback screen shows daily, weekly, and monthly body maps. Tap any muscle for a detailed breakdown and a shortcut back to its stretch.

## Authors

Erik Valadez-Ramos

## Notes

I was deep into development when I learned about Model/View/ViewModel (MVVM). I may still try and shift to this architecture in the future to aid in reading/updating.
Stretch Helper was developed as my senior project for Oregon Tech. It is not complete, but it has the core functionality required by the class, professor, and functional requirements.
Project Proposal was also added to demonstrate the early parts of the project.
