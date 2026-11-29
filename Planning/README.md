# Tellurian.Trains.Planning

Planner logic that only the Timetable Planner uses, built on the `Tellurian.Trains.Models.Timetables` package and tested in `Planning.Tests`. Logic that other apps also need belongs in the Models repository instead.

- **Layouts**: the shortest path between two locations of a layout, changing direction only where the location allows it (`PathFinder`, `TrainPath`).
- **Timetables**: the order of train segments on a graphical timetable stretch, the number of loco drivers needed minute by minute, the order of wagons along a train, and the settings for run times and stop durations.

The project is not published to NuGet.
