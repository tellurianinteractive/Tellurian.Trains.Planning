// Dragging a time handle of the selected train in the graphical timetable (TimeHandleLayer).
//
// Only browser plumbing lives here: the pointer is captured, its position is put through the inverse of
// getScreenCTM() so .NET gets the movement since the drag began in SVG user units (the units the graph is
// drawn in, whatever the page is scrolled or zoomed to), moves are reported at most once per animation frame,
// and while dragging every plain key goes to .NET instead of the page, so a key does not also reach the graph's
// own handlers; combinations with Ctrl, Alt or Meta are left to the browser. A drag the browser takes away (lost
// capture, a cancelled pointer, the window losing focus or being hidden) is reported as cancelled. Every report
// carries the token .NET gave the drag, so a report of a replaced drag can be told apart. What the movement and
// the keys mean is decided in .NET (TimeHandleDrag, TimeHandleLayer).

const ON_DRAG_MOVE = 'OnDragMove';
const ON_DRAG_END = 'OnDragEnd';
const ON_DRAG_CANCEL = 'OnDragCancel';
const ON_DRAG_KEY = 'OnDragKey';

let current = null;

export function startDrag(layer, dotNetRef, token, pointerId, clientX, clientY) {
    current?.cancel();
    current = new HandleDrag(layer, dotNetRef, token, pointerId, clientX, clientY);
}

// Stops a drag while the pointer is still down, such as when Esc cancels it: the click that comes with the release
// is still kept from the graph.
export function stopDrag() {
    if (!current) return;
    current.stop();
    current = null;
    document.addEventListener('pointerup', swallowNextClick, { capture: true, once: true });
}

// The click that follows the release of a dragged handle would otherwise reach the graph and select or deselect a
// train. A release followed by no click leaves nothing behind for a later click.
function swallowNextClick() {
    const swallow = c => { c.stopPropagation(); c.preventDefault(); };
    window.addEventListener('click', swallow, { capture: true, once: true });
    setTimeout(() => window.removeEventListener('click', swallow, { capture: true }), 0);
}

class HandleDrag {
    #svg;
    #dotNetRef;
    #token;
    #pointerId;
    #origin;
    #abort = new AbortController();
    #frame = 0;
    #pending = null;

    constructor(layer, dotNetRef, token, pointerId, clientX, clientY) {
        this.#svg = layer.ownerSVGElement;
        this.#dotNetRef = dotNetRef;
        this.#token = token;
        this.#pointerId = pointerId;
        this.#origin = this.#toUser(clientX, clientY);
        const signal = this.#abort.signal;
        try {
            this.#svg.setPointerCapture(pointerId);
            this.#svg.addEventListener('lostpointercapture', () => this.cancel(), { signal });
        } catch {
            // The pointer was already released; the pointerup below still ends the drag.
        }
        document.addEventListener('pointermove', e => this.#move(e), { signal });
        document.addEventListener('pointerup', e => this.#up(e), { signal });
        document.addEventListener('pointercancel', () => this.cancel(), { signal });
        document.addEventListener('visibilitychange', () => this.cancel(), { signal });
        window.addEventListener('blur', () => this.cancel(), { signal });
        window.addEventListener('keydown', e => this.#key(e), { signal, capture: true });
    }

    // Stops following the pointer without telling .NET.
    stop() {
        this.#abort.abort();
        if (this.#frame) cancelAnimationFrame(this.#frame);
        this.#frame = 0;
        try {
            if (this.#svg.hasPointerCapture(this.#pointerId)) this.#svg.releasePointerCapture(this.#pointerId);
        } catch {
            // Nothing captured any more.
        }
    }

    // Stops following the pointer and tells .NET the drag was cancelled.
    async cancel() {
        if (this.#abort.signal.aborted) return;
        this.stop();
        if (current === this) current = null;
        await this.#dotNetRef.invokeMethodAsync(ON_DRAG_CANCEL, this.#token);
    }

    #toUser(x, y) {
        const matrix = this.#svg.getScreenCTM();
        return matrix ? new DOMPoint(x, y).matrixTransform(matrix.inverse()) : new DOMPoint(x, y);
    }

    #delta(e) {
        const at = this.#toUser(e.clientX, e.clientY);
        return { x: at.x - this.#origin.x, y: at.y - this.#origin.y };
    }

    #move(e) {
        if (e.pointerId !== this.#pointerId) return;
        this.#pending = this.#delta(e);
        if (!this.#frame) this.#frame = requestAnimationFrame(() => this.#report());
    }

    async #report() {
        this.#frame = 0;
        const moved = this.#pending;
        this.#pending = null;
        if (moved) await this.#dotNetRef.invokeMethodAsync(ON_DRAG_MOVE, this.#token, moved.x, moved.y);
    }

    async #up(e) {
        if (e.pointerId !== this.#pointerId) return;
        const moved = this.#delta(e);
        this.stop();
        if (current === this) current = null;
        swallowNextClick();
        await this.#dotNetRef.invokeMethodAsync(ON_DRAG_END, this.#token, moved.x, moved.y);
    }

    async #key(e) {
        if (e.ctrlKey || e.altKey || e.metaKey) return;
        e.stopPropagation();
        e.preventDefault();
        await this.#dotNetRef.invokeMethodAsync(ON_DRAG_KEY, this.#token, e.key);
    }
}
