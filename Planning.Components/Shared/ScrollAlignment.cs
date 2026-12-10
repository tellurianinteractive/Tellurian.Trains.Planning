namespace Tellurian.Trains.Planning.Components.Shared;

/// <summary>Where an element scrolled into view ends up along the block axis.</summary>
internal enum ScrollAlignment
{
    /// <summary>Scroll as little as possible: not at all when the element is already in view.</summary>
    Nearest,

    /// <summary>Put the element in the middle.</summary>
    Center,
}
