namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// A clock that moves only when a test moves it, so the debounced save and the debounced validation never run on
/// their own while a test is running. Timers fire, on the calling thread, when <see cref="Advance"/> passes them.
/// </summary>
internal sealed class TestTimeProvider : TimeProvider
{
    private readonly List<TestTimer> _timers = [];
    private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => _now;

    // Timestamps follow the same standing clock, in ticks, so elapsed times move only with Advance.
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _now.UtcTicks;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new TestTimer(this, callback, state);
        timer.Change(dueTime, period);
        lock (_timers) _timers.Add(timer);
        return timer;
    }

    /// <summary>Moves the clock on, firing every timer that falls due.</summary>
    public void Advance(TimeSpan by)
    {
        _now += by;
        List<TestTimer> due;
        lock (_timers) due = [.. _timers.Where(t => t.DueAt <= _now)];
        foreach (var timer in due) timer.Fire();
    }

    private void Remove(TestTimer timer)
    {
        lock (_timers) _timers.Remove(timer);
    }

    private sealed class TestTimer(TestTimeProvider clock, TimerCallback callback, object? state) : ITimer
    {
        public DateTimeOffset? DueAt { get; private set; }

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            DueAt = dueTime == Timeout.InfiniteTimeSpan ? null : clock._now + dueTime;
            return true;
        }

        public void Fire()
        {
            DueAt = null;
            callback(state);
        }

        public void Dispose() => clock.Remove(this);

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
