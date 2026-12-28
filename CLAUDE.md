# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Tellurian.Trains.Planning is the Timetable Planner of the Tellurian Trains suite: a Blazor WebAssembly app for planning model railway operations (layouts, timetables, vehicle schedules, driver duties and the printed reports for a meeting). It is a .NET 11.0 solution. Nothing here is published to NuGet; the app is deployed to Azure Static Web Apps.

## Role in the suite

The model of the whole suite lives in the Models repository (`Tellurian.Trains.Models`, formerly `Tellurian.Trains.Schedules`) and reaches this repository as the `Tellurian.Trains.Models.*` NuGet packages. This repository references **Drawings** (layout drawings from Module Draw, formerly called hall plans; written as `.layoutdrawing.json`, while older `.hallplan.json` files still open, since the Import tab recognises a layout drawing by its content and accepts any `.json`), **Timetables** (plan, timetable, trains, schedules, duties, plan files) and **Timetables.Xpln** (XPLN import); **Layouts** (the operating layout) comes with them as a dependency. This app adds only app-specific functionality and user interface. When the app needs something the model lacks, extend the model in the Models repository instead of adding model types or mapping code here. All reading and writing of data formats and all serialisation belong in the Models repository. Background: the Models repository's `Documentation/CrossAppReview.md` and `Documentation/ModelHarmonisation.md`.

```
Planning/                   → Planning utilities on top of the model (Tellurian.Trains.Planning)
Planning.App.Translations/  → UI labels (.resx in en, da, de, nb, sv), help and content markdown, release notes, language selector
Planning.Components/        → Blazor components: tabs, graphs, reports, services, docking workspace
Planning.App/               → The Blazor WebAssembly host (the version is in Directory.Build.props)
Planning.Tests/             → Unit tests of Planning and the planner logic
Planning.Components.Tests/  → Unit tests of the components and services
Planning.App.Tests/         → Playwright end-to-end tests of the running app
tools/AppServer/            → Small static server used by scripts/test-aot.ps1 to serve a published build
```

Assemblies and root namespaces are `Tellurian.Trains.<folder name>` (for example `Tellurian.Trains.Planning.Components`); tools/AppServer is `Tellurian.Trains.Planning.Tools.AppServer`. Model namespaces are `Tellurian.Trains.Models.*`.

## Build Commands

```bash
# Build the whole solution (needs the wasm-tools workload: dotnet workload install wasm-tools)
dotnet build

# Unit tests
dotnet test --project Planning.Tests/Planning.Tests.csproj
dotnet test --project Planning.Components.Tests/Planning.Components.Tests.csproj

# A single test (Microsoft Testing Platform: the filter goes after --)
dotnet test --project Planning.Tests/Planning.Tests.csproj -- --filter "FullyQualifiedName~TrainSorting"

# Run the app (http://localhost:5097)
dotnet run --project Planning.App --launch-profile http

# AOT publish, serve it and run the end-to-end tests against it
pwsh scripts/test-aot.ps1
```

A wrong project path gives "Zero tests ran" (exit 5), not an error. If the build fails, `dotnet test` runs the last built DLL, so check for a clean build before trusting test output.

## End-to-end tests

`Planning.App.Tests` drives the app in headless Chromium with Microsoft.Playwright. Install the browser once after a build: `pwsh Planning.App.Tests/bin/Debug/net11.0/playwright.ps1 install chromium`. Without `PLANNING_APP_BASEURL` the fixture starts the app with `dotnet run --launch-profile http` (port 5097, from `Planning.App/Properties/launchSettings.json`, which is committed for this reason). If something else already listens on 5097 (such as a Visual Studio debug session) the tests silently run against it. To test a build of your own, serve it on another port with the Blazor dev server (`blazor-devserver.dll --applicationpath <bin>/Tellurian.Trains.Planning.App.dll --urls http://localhost:5298`) and set `PLANNING_APP_BASEURL=http://localhost:5298`. The app keeps its plan in IndexedDB (`planning.schedule.v2`, through `_content/Tellurian.Trains.Planning.Components/js/storage.js`). Saves are debounced by 750 ms.

## Release notes

The app's release notes are `Planning.App.Translations/wwwroot/Content/ReleaseNotes.md` with `.da`, `.de`, `.nb` and `.sv` translations. Update all five together. The version is `<Version>` in `Directory.Build.props`, shared by every project in the repo, shown in the top bar. Bump it together with the release notes. Each release has a section: in English `## Release x.y.z` with `Released yyyy-MM-dd` on the next line; the translations keep their own heading word (`## Version`, `## Versjon`) with their own date line (`Udgivet`, `Veröffentlicht am`, `Utgitt`, `Utgiven`). Release commits are titled "Release x.y.z". Never push tags by hand: pushing the bumped version to `master` deploys it (see CI/CD).

## CI/CD

- `.github/workflows/ci.yml`: on push and pull request, restores, builds and runs the unit tests and the end-to-end tests.
- `.github/workflows/build-and-deploy.yml`: on every push and pull request, publishes Planning.App (AOT with partial trimming). A push to `master` deploys it to Azure Static Web Apps only when `<Version>` in `Directory.Build.props` has no tag `v<Version>` yet. After a successful deploy the workflow creates the tag and a GitHub release with that version's section of the English release notes; the run fails before deploying if that section, its date line or a bullet is missing. Pull requests are never deployed. A manual run with `force` redeploys the current version. It needs the repository secret `AZURE_STATIC_WEB_APPS_API_TOKEN_HAPPY_ISLAND_09315CF03`.

## Local NuGet Development

This repo references the `Tellurian.Trains.Models.Drawings`, `.Timetables` and `.Timetables.Xpln` packages (and gets `.Layouts` through them), which may come from the local feed (`C:\NuGets` on Windows, `~/NuGets` on a Mac) during development. They share one version, the `ModelsVersion` property in `Directory.Build.props`, which every `Tellurian.Trains.Models.*` `<PackageReference>` uses (`Version="$(ModelsVersion)"`). When iterating on those libraries locally, set `ModelsVersion` to the library's local patch version. CI will reject any local-only version with NU1101 — the library must be publicly published before the app can ship with its changes.

Full workflow: user-level `local-nuget-development` skill.

## Language & Framework

- C# (`LangVersion` latest) with nullable reference types and implicit usings enabled.
- The target framework is set only in `Directory.Build.props` (`AppTargetFramework`), and the SDK in `global.json`.
- Strict build: `AnalysisLevel` latest-all, `EnforceCodeStyleInBuild`, `MSTestAnalysisMode` All and `TreatWarningsAsErrors`, so any warning fails the build. A rule is configured off only with a written reason: for the whole repository in `.globalconfig` (which also reaches the code generated from `.razor` files), for test projects in `.editorconfig`. A single exception uses `[SuppressMessage(..., Justification = "...")]` on the narrowest scope. Never `<NoWarn>`.
- Nothing here is packable, so no project generates XML documentation.
- Test projects use MSTest.Sdk (version in `global.json`) with the Microsoft.Testing.Platform runner. Planning.Tests and Planning.Components.Tests run in parallel per method; Planning.App.Tests runs serially (`_AssemblySettings.cs`).

## Code Review

Reviews and the definition of done follow the user-level `tellurian-review` skill, the strict baseline common to all Tellurian.Trains repos. Rules in this file add to it; where they contradict it, raise the conflict.
