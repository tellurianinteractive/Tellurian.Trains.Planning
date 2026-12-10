// Scrolls the first element inside root that matches selector into view. Where to scroll to is decided in .NET
// (ScrollIntoViewInterop); this only applies it.
export function scrollIntoView(root, selector, block) {
    root?.querySelector(selector)?.scrollIntoView({ block: block, inline: 'nearest' });
}
