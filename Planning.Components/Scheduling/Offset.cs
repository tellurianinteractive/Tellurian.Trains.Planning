namespace Tellurian.Trains.Planning.Components.Scheduling;

public readonly record struct Offset(int X, int Y)
{
    public bool IsInvalid { get; private init; }
    public static Offset Invalid => new(0, 0) { IsInvalid = true };
    public static Offset operator +(Offset a, Offset b) => a.IsInvalid ? b : b.IsInvalid ? a : new(a.X + b.X, a.Y + b.Y);
    public static Offset operator -(Offset a, Offset b) => a.IsInvalid ? b : b.IsInvalid ? a : new(a.X - b.X, a.Y - b.Y);
    public static Offset Add(Offset a, Offset b) => a + b;
    public static Offset Subtract(Offset a, Offset b) => a - b;
}
