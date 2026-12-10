namespace Tellurian.Trains.Planning.Components.Shared;

internal static class ScrollAlignmentExtensions
{
    extension(ScrollAlignment alignment)
    {
        // The value of the browser's scrollIntoView block option.
        internal string BlockValue() => alignment switch
        {
            ScrollAlignment.Nearest => "nearest",
            ScrollAlignment.Center => "center",
            _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, null),
        };
    }
}
