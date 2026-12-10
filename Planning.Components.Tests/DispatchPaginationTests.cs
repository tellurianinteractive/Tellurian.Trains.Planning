using Tellurian.Trains.Planning.Components.Reporting.Dispatch;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Covers how a station's dispatch list is broken into printed pages: what a row costs, where the break
/// falls, and the rule that no page ever carries two stations.
/// </summary>
[TestClass]
public class DispatchPaginationTests
{
    // Short forms, as every printed report asks for: the sessions column then holds "All" rather than
    // "All sessions", which in a 14 mm column wraps and would make these tests about that instead of
    // about the notes they are measuring.
    private static readonly SessionsSettings Settings =
        new() { MaxNumberOfSessions = 4, UseShortWeekdayNames = true };
    private static readonly int SessionCount = SessionsFormatting.PositionsOf(Settings).Count;

    private static string LanguageCode => System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName;

    // Room for exactly five note-free rows, so a break is reached without building a hundred trains.
    // Round numbers, so a test states what it means rather than the calibrated millimetres.
    private static readonly DispatchPageGeometry Geometry = DispatchPageGeometry.A4Landscape with
    {
        PrintableHeightMm = 40,
        HeadingHeightMm = 10,
        ColumnHeaderHeightMm = 5,
        RowHeightMm = 5,
        NoteLineHeightMm = 4,
    };

    // A timetable of one two-station layout with the given number of trains, each running from the first
    // station to the second. Every train therefore contributes exactly one row to each station: a
    // departure where it originates and an arrival where it terminates.
    private static Timetable CreateTimetable(int trainCount)
    {
        var layout = new Layout { Name = "Test" };
        var first = layout.Add(NewStation(1, "Munkeröd", "Mkd"));
        var last = layout.Add(NewStation(2, "Slokärr", "Slk"));
        layout.Add(new TrackStretch(1, first, last, 10));

        var timetable = new Timetable("Test", layout);
        for (var i = 0; i < trainCount; i++)
        {
            var start = Time.FromHourAndMinute(8, 0).AddMinutes(i * 30);
            var train = new Train(i + 1, 1000 + i);
            train.Add(new StationCall((i * 10) + 1, first["1"], start.AddMinutes(-10), start));
            var arrival = start.AddMinutes(15);
            var lastCall = train.Add(new StationCall((i * 10) + 2, last["1"], arrival, arrival.AddMinutes(5)));
            lastCall.IsArrival = true;
            timetable.Add(train);
        }
        return timetable;
    }

    // Three stations in a row and the given number of trains from the first to the last, each running
    // straight through the middle one (no stop, equal times).
    private static Timetable CreateTimetableThrough(int trainCount, DispatchListLayout rows)
    {
        var layout = new Layout { Name = "Test" };
        var first = layout.Add(NewStation(1, "Munkeröd", "Mkd"));
        var middle = layout.Add(NewStation(2, "Slokärr", "Slk"));
        var last = layout.Add(NewStation(3, "Stilkøbing", "Stk"));
        layout.Add(new TrackStretch(1, first, middle, 10));
        layout.Add(new TrackStretch(2, middle, last, 10));

        var timetable = new Timetable("Test", layout);
        timetable.Settings.General.DispatchListLayout = rows;
        for (var i = 0; i < trainCount; i++)
        {
            var start = Time.FromHourAndMinute(8, 0).AddMinutes(i * 30);
            var train = new Train(i + 1, 1000 + i);
            train.Add(new StationCall((i * 10) + 1, first["1"], start.AddMinutes(-10), start));
            train.Add(new StationCall((i * 10) + 2, middle["1"], start.AddMinutes(10), start.AddMinutes(10)));
            var lastCall = train.Add(new StationCall((i * 10) + 3, last["1"], start.AddMinutes(20), start.AddMinutes(25)));
            lastCall.IsArrival = true;
            timetable.Add(train);
        }
        return timetable;
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1"));
        return station;
    }

    private static DispatchList ListFor(Timetable timetable, string name) =>
        DispatchList.Create(
            timetable.Layout.OperationLocations.Single(l => l.Name == name), timetable.Trains, Settings);

    private static IReadOnlyList<DispatchPage> Paginate(params DispatchList[] lists) =>
        DispatchPaginator.BuildPages(lists, SessionCount, Geometry);

    [TestMethod]
    public void ARowWithAtMostOneShortNoteCostsOneLine()
    {
        var timetable = CreateTimetable(1);
        var list = ListFor(timetable, "Munkeröd");
        var bare = DispatchPaginator.HeightMmOf(list.Rows.Single(), SessionCount, Geometry);

        timetable.Trains.Single().Calls[0].Notes.Add(new TextCallNote("short", LanguageCode) { IsForDeparture = true });
        var withOne = DispatchPaginator.HeightMmOf(
            ListFor(timetable, "Munkeröd").Rows.Single(), SessionCount, Geometry);

        // The first note sits on the row's own line, so it costs nothing extra.
        Assert.AreEqual(Geometry.RowHeightMm, bare);
        Assert.AreEqual(bare, withOne);
    }

    [TestMethod]
    public void EachNoteBeyondTheFirstCostsAnotherLine()
    {
        var timetable = CreateTimetable(1);
        var call = timetable.Trains.Single().Calls[0];
        call.Notes.Add(new TextCallNote("one", LanguageCode, 1) { IsForDeparture = true });
        call.Notes.Add(new TextCallNote("two", LanguageCode, 2) { IsForDeparture = true });
        call.Notes.Add(new TextCallNote("three", LanguageCode, 3) { IsForDeparture = true });

        var height = DispatchPaginator.HeightMmOf(
            ListFor(timetable, "Munkeröd").Rows.Single(), SessionCount, Geometry);

        // The first note shares the row's own line; the other two each add a note line.
        Assert.AreEqual(Geometry.RowHeightMm + (2 * Geometry.NoteLineHeightMm), height);
    }

    [TestMethod]
    public void ANoteTooLongForItsColumnIsChargedForTheLinesItWrapsOnto()
    {
        var timetable = CreateTimetable(1);
        var perLine = Geometry.CharactersPerNoteLine(SessionCount);
        timetable.Trains.Single().Calls[0].Notes.Add(
            new TextCallNote(new string('x', (perLine * 2) + 1), LanguageCode) { IsForDeparture = true });

        var height = DispatchPaginator.HeightMmOf(
            ListFor(timetable, "Munkeröd").Rows.Single(), SessionCount, Geometry);

        // A note too long for the column takes the extra lines whether or not the estimate expected it,
        // and a page that overflows loses the rows off the foot of it without a word.
        Assert.AreEqual(Geometry.RowHeightMm + (2 * Geometry.NoteLineHeightMm), height);
    }

    [TestMethod]
    public void ARowIsAsTallAsItsTallestCellNotJustItsNotes()
    {
        var timetable = CreateTimetable(1);
        // Narrow enough that even the short "All" wraps.
        var narrow = Geometry with { SessionsColumnWidthMm = Geometry.CellPaddingWidthMm + Geometry.NoteCharacterWidthMm };
        var row = ListFor(timetable, "Munkeröd").Rows.Single();

        var height = DispatchPaginator.HeightMmOf(row, SessionCount, narrow);

        // The sessions column wraps rather than truncate, so its extra lines have to be paid for even on
        // a row carrying no notes at all.
        Assert.IsEmpty(row.PrintingNotes, "The fixture needs a row whose height can only come from its sessions.");
        Assert.IsGreaterThan(narrow.CharactersPerSessionsLine, row.SessionsText.Length, "It must wrap.");
        Assert.IsGreaterThan(Geometry.RowHeightMm, height);
    }

    [TestMethod]
    public void WrappingIsCountedByWordsNotByDividingTheLength()
    {
        // Six characters is what a 14 mm sessions column fits. Dividing 19 by 6 gives three lines, but
        // the words do not pack that way — it renders on four, and the line nobody charged for is a row
        // that falls off the foot of the page.
        Assert.AreEqual(4, DispatchPaginator.LinesOf("None On demand only", 6));
        Assert.AreEqual(1, DispatchPaginator.LinesOf("All", 6));

        // A word too long for the line breaks across lines of its own rather than looping forever.
        Assert.AreEqual(3, DispatchPaginator.LinesOf(new string('x', 13), 6));
    }

    [TestMethod]
    public void MeasuredWordWidthsDecideTheLinesNotTheCharacterCount()
    {
        // Ten-millimetre words and 1 mm spaces, in a 25 mm column (margin aside): two words fit a line.
        var measure = new NoteTextMeasure(
            new Dictionary<string, double> { ["aaaa"] = 10, ["bbbb"] = 10, ["cccc"] = 10 }, 1);

        Assert.AreEqual(1, measure.LinesOf("aaaa bbbb", 25));
        Assert.AreEqual(2, measure.LinesOf("aaaa bbbb cccc", 25));
        // A narrower font (smaller widths) fits the same words on fewer lines.
        var narrow = new NoteTextMeasure(
            new Dictionary<string, double> { ["aaaa"] = 5, ["bbbb"] = 5, ["cccc"] = 5 }, 1);
        Assert.AreEqual(1, narrow.LinesOf("aaaa bbbb cccc", 25));
    }

    [TestMethod]
    public void AnUnmeasuredWordLeavesTheCharacterEstimateToDecide()
    {
        var measure = new NoteTextMeasure(new Dictionary<string, double> { ["aaaa"] = 10 }, 1);

        Assert.IsNull(measure.LinesOf("aaaa unknown", 25));
    }

    [TestMethod]
    public void TheCellPaddingIsTakenOffTheWidthTextWrapsWithin()
    {
        // 2 mm of a 14 mm column is a sixth of it; measuring against the column rather than the text
        // width is what let a value wrap onto an uncharged line.
        var geometry = DispatchPageGeometry.A4Landscape;

        Assert.AreEqual(
            (int)((geometry.SessionsColumnWidthMm - geometry.CellPaddingWidthMm) / geometry.NoteCharacterWidthMm),
            geometry.CharactersPerSessionsLine);
    }

    [TestMethod]
    public void ALongOperatingPeriodNarrowsTheNotesAndWrapsThemSooner()
    {
        var geometry = DispatchPageGeometry.A4Landscape;

        // Every tick-off column is taken off the notes, which take whatever the grid leaves.
        Assert.IsLessThan(geometry.CharactersPerNoteLine(4), geometry.CharactersPerNoteLine(14));
    }

    [TestMethod]
    public void RowsFillAPageBeforeSpillingOntoTheNext()
    {
        // Five trains departing Munkeröd: five rows, exactly the page budget.
        var pages = Paginate(ListFor(CreateTimetable(5), "Munkeröd"));

        Assert.HasCount(1, pages);
        Assert.HasCount(5, pages.Single().Rows);
    }

    [TestMethod]
    public void TheRowThatWouldOverflowStartsANewPage()
    {
        var pages = Paginate(ListFor(CreateTimetable(6), "Munkeröd"));

        Assert.HasCount(2, pages);
        Assert.HasCount(5, pages[0].Rows);
        Assert.HasCount(1, pages[1].Rows);
    }

    [TestMethod]
    [DataRow(DispatchListLayout.TwoRows, new[] { 5, 5 }, DisplayName = "two rows a train")]
    [DataRow(DispatchListLayout.Compact, new[] { 5 }, DisplayName = "one row a train")]
    public void TheLayoutDecidesHowManyRowsTheTrainsThroughAStationTake(DispatchListLayout rows, int[] rowsPerPage)
    {
        // Five trains through Slokärr, each running straight through: ten rows in two pages, or five in one.
        var pages = Paginate(ListFor(CreateTimetableThrough(5, rows), "Slokärr"));

        Assert.AreSequenceEqual(rowsPerPage, pages.Select(page => page.Rows.Count).ToArray());
    }

    [TestMethod]
    public void ACompactRowIsChargedForTheNotesOfBothClearances()
    {
        var timetable = CreateTimetableThrough(1, DispatchListLayout.TwoRows);
        var call = timetable.Trains.Single().Calls[1];
        call.Notes.Add(new TextCallNote("in", LanguageCode, 1) { IsForArrival = true });
        call.Notes.Add(new TextCallNote("out", LanguageCode, 2) { IsForDeparture = true });
        var pair = ListFor(timetable, "Slokärr").Rows.Select(row => DispatchPaginator.HeightMmOf(row, SessionCount, Geometry)).ToList();

        timetable.Settings.General.DispatchListLayout = DispatchListLayout.Compact;
        var compact = DispatchPaginator.HeightMmOf(ListFor(timetable, "Slokärr").Rows.Single(), SessionCount, Geometry);

        // Each row of the pair carries the derived notes of its own half too, so the one row carries more
        // notes than either; it is charged a line for each beyond the first.
        var notes = ListFor(timetable, "Slokärr").Rows.Single().PrintingNotes.Count;
        Assert.AreEqual(Geometry.RowHeightMm + ((notes - 1) * Geometry.NoteLineHeightMm), compact, 0.01);
        Assert.IsTrue(pair.All(height => height < compact));
    }

    [TestMethod]
    public void PagesAreNumberedAcrossTheWholeReport()
    {
        // Six rows at each station: two pages each, numbered straight through rather than restarting.
        var timetable = CreateTimetable(6);
        var pages = Paginate(ListFor(timetable, "Munkeröd"), ListFor(timetable, "Slokärr"));

        Assert.AreSequenceEqual([1, 2, 3, 4], pages.Select(p => p.PageNumber).ToArray());
    }

    [TestMethod]
    public void EveryStationStartsOnItsOwnPage()
    {
        var timetable = CreateTimetable(2);
        var pages = Paginate(ListFor(timetable, "Munkeröd"), ListFor(timetable, "Slokärr"));

        // The pile is torn apart and handed out, so a page carrying the tail of one station and the head
        // of another would belong to neither — even though these two would fit on one sheet together.
        Assert.HasCount(2, pages);
        Assert.AreEqual("Munkeröd", pages[0].List.Name);
        Assert.AreEqual("Slokärr", pages[1].List.Name);
    }

    [TestMethod]
    public void AHeadingThatFitsOnOneLineCostsOnlyTheHeadingLine()
    {
        var list = ListFor(CreateTimetable(1), "Munkeröd");

        Assert.AreEqual(Geometry.HeadingHeightMm, DispatchPaginator.HeadingHeightMmOf(list, Geometry));
    }

    [TestMethod]
    public void ATrainControllerWorkingManyLocationsWrapsTheHeadingAndThePageTakesFewerRows()
    {
        // "Munkeröd" (8 large characters, 40 mm) and "Zugleiter: Ort 1, …, Ort 10" (80 small ones, 200 mm) fill
        // 242 mm of the 277 mm line, so the interval (11 large characters, 55 mm) wraps onto a second, large line.
        var list = ListFor(CreateTimetable(5), "Munkeröd");
        var controller = new TrainController { Id = 1, Name = "Zugleiter" };
        List<OperationLocation> worked = [.. Enumerable.Range(1, 10).Select(i => (OperationLocation)NewStation(100 + i, $"Ort {i}", $"O{i}"))];
        var wide = list with { SeatedTrainControllers = [new SeatedTrainController(controller, worked)] };
        Assert.HasCount(80, wide.TrainControllerLocations!);

        Assert.AreEqual(Geometry.HeadingHeightMm + Geometry.HeadingLargeLineHeightMm, DispatchPaginator.HeadingHeightMmOf(wide, Geometry));
        // The second line leaves 12 mm below the column headers: two rows a page instead of five.
        Assert.AreSequenceEqual([2, 2, 1], Paginate(wide).Select(page => page.Rows.Count).ToArray());
    }

    [TestMethod]
    public void APartWiderThanThePageWrapsWithinItselfAndEveryLineIsCharged()
    {
        var list = ListFor(CreateTimetable(1), "Munkeröd");
        var controller = new TrainController { Id = 1, Name = "Zugleiter" };
        List<OperationLocation> worked = [.. Enumerable.Range(1, 40).Select(i => (OperationLocation)NewStation(100 + i, $"Ort {i}", $"O{i}"))];
        var wide = list with { SeatedTrainControllers = [new SeatedTrainController(controller, worked)] };
        var width = wide.TrainControllerLocations!.Length * Geometry.HeadingSmallCharacterWidthMm;
        var lines = (int)Math.Ceiling(width / Geometry.PrintableWidthMm);

        // The title alone on the first line, the locations on lines of their own, the interval after them.
        Assert.AreEqual(
            Geometry.HeadingHeightMm + (lines * Geometry.HeadingSmallLineHeightMm) + Geometry.HeadingLargeLineHeightMm,
            DispatchPaginator.HeadingHeightMmOf(wide, Geometry));
    }

    [TestMethod]
    public void AStationWithNoTrainsStillGetsAPage()
    {
        var timetable = CreateTimetable(0);

        // A dispatcher handed nothing cannot tell an empty list from a list that was never printed.
        var page = Paginate(ListFor(timetable, "Munkeröd")).Single();
        Assert.IsEmpty(page.Rows);
        Assert.IsNull(page.FirstTime);
    }

    [TestMethod]
    public void APageKnowsTheIntervalItCovers()
    {
        var page = Paginate(ListFor(CreateTimetable(3), "Munkeröd")).Single();

        // The heading states it, which is how a reader finds the right sheet in a station's pile.
        Assert.IsNotNull(page.FirstTime);
        Assert.IsNotNull(page.LastTime);
        Assert.AreEqual("08:00", page.FirstTime.Value.HHMM());
        Assert.AreEqual("09:00", page.LastTime.Value.HHMM());
    }
}
