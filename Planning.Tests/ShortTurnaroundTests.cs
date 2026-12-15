using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>A return train leaves time to turn round, and a shorter turnaround is found before it is planned.</summary>
[TestClass]
public class ShortTurnaroundTests
{
    private static Plan SimplePlan()
    {
        var plan = new Plan("Test", TestLayoutFactory.NewTimetable("Test", TestLayoutFactory.CreateSimpleLayout()));
        // A runaround takes 25 fast-clock minutes: 5 real minutes at clock speed 5.
        plan.Timetable.Settings.TimeAndSpeed.FastClockSpeed = 5;
        return plan;
    }

    private static Train Outward(Plan plan, int minimumTurnaround = 0, bool reversible = false)
    {
        var category = new TrainCategory { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, MinimumTurnaroundMinutes = minimumTurnaround };
        var train = plan.Create(category, Location(plan, "M2"), Location(plan, "Hm"), Time.FromHourAndMinute(8, 0), preparationMinutes: 5, finishingMinutes: 5, reversible: reversible);
        Assert.IsNotNull(train);
        return train;
    }

    private static OperationLocation Location(Plan plan, string signature) =>
        plan.Layout.OperationLocations.First(l => l.Signature == signature);

    private static Time Arrival(Train train) => train.CallsInRunOrder[^1].Arrival;

    [TestMethod]
    [DataRow(false, 0, 25)] // The loco is run round.
    [DataRow(true, 0, 10)]  // Finishing and preparing take longest.
    [DataRow(true, 18, 18)]
    [DataRow(false, 40, 40)]
    public void AReturnAsSoonAsPossibleWaitsForTheLongestOfTheTimesNeeded(bool reversible, int minimumTurnaround, int expected)
    {
        var plan = SimplePlan();
        var train = Outward(plan, minimumTurnaround, reversible);

        var back = plan.CreateReturn(train, preparationMinutes: 5, finishingMinutes: 5);

        Assert.IsNotNull(back);
        Assert.AreEqual(Arrival(train).AddMinutes(expected), back.CallsInRunOrder[0].Departure);
    }

    [TestMethod]
    public void AReturnDepartingTooEarlyIsFound()
    {
        var plan = SimplePlan();
        var train = Outward(plan);

        Assert.AreEqual(new ShortTurnaround(24, 25), plan.ShortTurnaroundForReturn(train, Arrival(train).AddMinutes(24)));
        Assert.IsNull(plan.ShortTurnaroundForReturn(train, Arrival(train).AddMinutes(25)));
        Assert.IsNull(plan.ShortTurnaroundForReturn(train, Arrival(train).AddMinutes(-1)), "It departs before the train arrives, so it does not return from it.");
    }

    [TestMethod]
    public void ACloneRunningBackIsMeasuredFromTheArrivalNotFromTheEndOfTheDuty()
    {
        var plan = SimplePlan();
        var train = Outward(plan); // Finished 5 minutes after its arrival.

        Assert.AreEqual(new ShortTurnaround(24, 25), plan.ShortTurnaroundForClone(train, 19));
        Assert.IsNull(plan.ShortTurnaroundForClone(train, 20));
    }

    [TestMethod]
    public void ATrainAddedToAScheduleTooSoonAfterTheOneBeforeIsFound()
    {
        var plan = SimplePlan();
        var train = Outward(plan);
        var back = plan.CreateReturn(train, Arrival(train).AddMinutes(10), 5, 5);
        Assert.IsNotNull(back);

        Assert.AreEqual(new ShortTurnaround(10, 25), plan.ShortTurnaroundBetween(train.AsTrainPart, back.AsTrainPart));
    }
}
