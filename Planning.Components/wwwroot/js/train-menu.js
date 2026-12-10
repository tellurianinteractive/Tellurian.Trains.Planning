// The menu of a train in the graphical timetable (TrainContextMenu).
//
// Only browser plumbing lives here: the menu is placed where it was asked for, at the pointer or, when asked for
// from the keyboard, at the train's line, and kept inside the window; its first item that can be chosen gets the
// focus, and the arrow keys, Home and End move the focus between its items. When the menu goes, the focus goes back
// to the graph it was asked for in, or else to the graph toolbar, so the graph's keys (Esc, Ctrl+Z, Shift+F10) work
// again at once. What the items do is decided in .NET.

const ITEMS = '[role^="menuitem"]:not([disabled])';
const GRAPH = '.graph-container';
const TOOLBAR_BUTTONS = '.graph-toolbar button:not([disabled])';
// Space kept between the menu and the edge of the window.
const MARGIN = 4;
// Asked for from the keyboard, the menu opens this far into the train's line, at most, from its top left corner.
const MAX_ANCHOR_INSET = 40;

let returnTo = null;

export function show(menu, clientX, clientY, root, selector) {
    if (!menu) return;
    let x = clientX;
    let y = clientY;
    const line = root?.querySelector(selector);
    if (x === null || y === null) {
        const anchor = line?.getBoundingClientRect();
        x = anchor ? anchor.left + Math.min(anchor.width / 2, MAX_ANCHOR_INSET) : MARGIN;
        y = anchor ? anchor.top + Math.min(anchor.height / 2, MAX_ANCHOR_INSET) : MARGIN;
        returnTo = line?.closest(GRAPH) ?? null;
    } else {
        returnTo = graphAt(root, x, y) ?? line?.closest(GRAPH) ?? null;
    }
    const size = menu.getBoundingClientRect();
    x = Math.max(MARGIN, Math.min(x, window.innerWidth - size.width - MARGIN));
    y = Math.max(MARGIN, Math.min(y, window.innerHeight - size.height - MARGIN));
    menu.style.left = `${x}px`;
    menu.style.top = `${y}px`;
    menu.style.visibility = 'visible';
    if (!menu.dataset.keys) {
        menu.dataset.keys = 'on';
        menu.addEventListener('keydown', e => moveFocus(menu, e));
    }
    menu.querySelector(ITEMS)?.focus();
}

// Gives the focus back to the graph the menu was asked for in, or to the toolbar when that graph has gone. Nothing
// is focused when neither is on the page any more, such as after opening the train in the Trains tab, nor when the
// focus has already moved on to something else, such as a dialog the chosen item opened.
export function restoreFocus() {
    const target = returnTo;
    returnTo = null;
    const active = document.activeElement;
    if (active && active !== document.body && active.isConnected && !active.closest('.train-menu')) return;
    if (target?.isConnected) {
        target.focus();
        return;
    }
    document.querySelector(TOOLBAR_BUTTONS)?.focus();
}

function graphAt(root, x, y) {
    for (const graph of root?.querySelectorAll(GRAPH) ?? []) {
        const box = graph.getBoundingClientRect();
        if (x >= box.left && x <= box.right && y >= box.top && y <= box.bottom) return graph;
    }
    return null;
}

function moveFocus(menu, e) {
    const items = [...menu.querySelectorAll(ITEMS)];
    if (items.length === 0) return;
    const at = items.indexOf(document.activeElement);
    let next;
    switch (e.key) {
        case 'ArrowDown': next = (at + 1) % items.length; break;
        case 'ArrowUp': next = (at - 1 + items.length) % items.length; break;
        case 'Home': next = 0; break;
        case 'End': next = items.length - 1; break;
        default: return;
    }
    e.preventDefault();
    items[next].focus();
}
