# Tellurian.Trains.Planning

**The Timetable Planner of the Tellurian Trains suite.** A Blazor WebAssembly app for planning
model railway operations at a module meeting: the layout's operation locations and stretches,
the timetable and its trains, vehicle schedules and loco driver duties, and the printed reports
the participants use during the meeting.

The app runs in the browser and keeps its plan there. It is available in English, Danish, German,
Norwegian and Swedish.

## Built on the shared model

The domain model, the file formats and the XPLN import come from the `Tellurian.Trains.Models.*`
NuGet packages, made in the Models repository. This repository holds only the app and its user
interface.

## Repository layout

| Folder | Content |
|---|---|
| `Planning.App` | The Blazor WebAssembly app |
| `Planning.Components` | Pages, components, graphs and reports |
| `Planning.App.Translations` | Labels, help texts and release notes in five languages |
| `Planning` | Planning utilities on top of the model |
| `*.Tests` | Unit tests, and Playwright end-to-end tests in `Planning.App.Tests` |
| `Documentation` | Requirements specification and other specifications of the app |

## Building

```bash
dotnet workload install wasm-tools
dotnet build
dotnet run --project Planning.App
```

See [CLAUDE.md](CLAUDE.md) for the test commands and the end-to-end test setup, and
[the release notes](Planning.App.Translations/wwwroot/Content/ReleaseNotes.md) for what has changed.
