using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Reporting.Dispatch;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// The printed page of a station's dispatch list in each dispatch list layout: a train that arrives and departs on
/// an arrival and a departure row, or on one compact row worked at the departure.
/// </summary>
[TestClass]
public sealed class StationDispatchTableTests
{
    private static readonly SessionsSettings Settings = SessionsSettings.UseSessions(4);

    [TestMethod]
    public async Task TwoRowsPrintsAnArrivalRowAndADepartureRow()
    {
        await using var context = NewContext();

        var page = Render(context, DispatchListLayout.TwoRows);

        var rows = page.FindAll("tbody tr");
        Assert.HasCount(2, rows);
        Assert.AreEqual("arrival", rows[0].ClassName);
        Assert.AreEqual("departure", rows[1].ClassName);
        Assert.IsTrue(rows.All(row => row.QuerySelector("td.arr")!.TextContent == "12:10"));
    }

    [TestMethod]
    public async Task CompactPrintsOneSoleRowAtTheDepartureWithoutTheArrivalTime()
    {
        await using var context = NewContext();

        var page = Render(context, DispatchListLayout.Compact);

        var row = page.FindAll("tbody tr").Single();
        Assert.AreEqual("departure sole", row.ClassName);
        Assert.AreEqual(string.Empty, row.QuerySelector("td.arr")!.TextContent);
        Assert.AreEqual("Munkeröd", row.QuerySelector("td.from")!.TextContent);
        Assert.AreEqual("12:13", row.QuerySelector("td.dep")!.TextContent);
        Assert.AreEqual("Stilkøbing", row.QuerySelector("td.to")!.TextContent);
    }

    private static IRenderedComponent<StationDispatchTable> Render(BunitContext context, DispatchListLayout rows)
    {
        var timetable = CreateTimetable(rows);
        var middle = timetable.Layout.OperationLocations.Single(location => location.Name == "Slokärr");
        var list = DispatchList.Create(middle, timetable.Trains, Settings);
        return context.Render<StationDispatchTable>(parameters => parameters
            .Add(p => p.Page, new DispatchPage(list, list.Rows, 1))
            .Add(p => p.Settings, Settings));
    }

    // Three manned stations in a row and one train standing three minutes at the middle one.
    private static Timetable CreateTimetable(DispatchListLayout rows)
    {
        var layout = new Layout { Name = "Test" };
        var first = layout.Add(NewStation(1, "Munkeröd", "Mkd"));
        var middle = layout.Add(NewStation(2, "Slokärr", "Slk"));
        var last = layout.Add(NewStation(3, "Stilkøbing", "Stk"));
        layout.Add(new TrackStretch(1, first, middle, 10));
        layout.Add(new TrackStretch(2, middle, last, 10));

        var timetable = new Timetable("Test", layout);
        timetable.Settings.General.DispatchListLayout = rows;
        var train = new Train(1, 1234);
        var start = Time.FromHourAndMinute(12, 00);
        train.Add(new StationCall(10, first["1"], start.AddMinutes(-60), start));
        var middleCall = train.Add(new StationCall(11, middle["1"], start.AddMinutes(10), start.AddMinutes(13)));
        var lastCall = train.Add(new StationCall(12, last["1"], start.AddMinutes(33), start.AddMinutes(50)));
        middleCall.IsArrival = middleCall.IsDeparture = true;
        lastCall.IsArrival = true;
        timetable.Add(train);
        return timetable;
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1"));
        return station;
    }

    // A translator that answers with the resource key, as the report needs no more here.
    private static BunitContext NewContext()
    {
        var context = new BunitContext();
        context.Services.AddSingleton<Translator>(key => key ?? string.Empty);
        return context;
    }
}
