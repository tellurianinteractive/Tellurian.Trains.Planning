The **Graphical timetable** tab draws a train-graph (time–distance diagram) for the timetable
stretches you select.

### Choosing what to show

Tick one or more **timetable stretches** to draw. Each selected stretch is drawn as its own
graph. Stretches come from the **Stretches** tab; if none are defined, there is nothing to draw.

#### Showing one half

When a **break time** is set under **Settings › General**, a **Show** selector appears with
**Whole graph**, **First half** and **Last half**. The first half runs from the start of operation
to the break; the last half runs from the break to the end. Picking a half draws only that part of
the day, which keeps the graph readable on smaller screens — especially with a vertical time axis.
The selector is hidden when no break time is set.

### Copying trains

**Clone trains** copies the trains you select. Give the number of minutes the copy is offset by —
positive is later, negative earlier — and each selected train is copied once.

Tick **Opposite direction?** and the copy runs the same route backwards instead, from where the train
ended to where it began. Every run time and every stop is kept, the preparation and finishing-up times
follow the copy to its own ends, and it takes a number from the opposite direction's series. The
minutes are then counted from the copied train's last departure, so they say how long after that train
is put away the working back sets off.

Tick **Repeat?** under **Repeat trains** to make a series instead of a single copy: the first copy is
made at the offset you gave, and one more every interval until a copy would depart after the end time.
This is the same repeat as when a train is added, but on a train that already exists — so the first
train can be adjusted until it runs as it should before the rest are copied from it.

A copy that would run outside the plan's start and end times is not made.

### Reading the graph

Stations are spaced along one axis and time along the other; each train is a sloped line coloured
by its category. The orientation, spacing and labels are controlled from
**Settings › Graphical timetable**.

### Selecting a train

Click a train's line or label to select it. The selected train is drawn wider and on top of the other
trains, which are toned down. It is selected in every graph shown, and in the **Trains** tab too. Click
an empty part of the graph, or press **Esc**, to clear the selection.

Double-click a train to open it in the **Trains** tab, with the train expanded and scrolled into view.
When a **Trains** tab is open beside the graph in the **Workspace**, the train is shown there instead,
and the graph stays where it is.

Choosing a conflict about a train in the list of **Conflicts** selects that train as well.

### Changing times in the graph

The selected train has a small square, a **handle**, at each of its arrival and departure times in the
graph, including its first arrival (when the loco driver starts duty) and its last departure (when duty
ends). An arrival handle sits just before its time and a departure handle just after it, so a train
passing a station has two handles side by side. Drag a handle along the time axis to change that time
in whole minutes. While you drag, the changed train is drawn dashed and the new time is shown beside the
handle; nothing is changed until you let go. Press **Esc** while dragging to cancel.

- Drag a **departure**, and that departure and every later time of the train move by the same amount,
  the last departure included.
- Drag an **arrival**, and that arrival and every earlier time move by the same amount, the first
  arrival included.
- Drag the **first arrival**, and only the start of duty changes.
- Drag the **last departure**, and only the end of duty changes.

A departure cannot be dragged to before the train's arrival at the same station, nor an arrival to after
its departure. A change that would take the train outside the plan's start and end times is not made,
unless **Extend plan times automatically?** is ticked under **Settings › General**.

**Undo** in the toolbar, or **Ctrl+Z** while the graph has the focus (click in it first), undoes the
latest change made in the graph; point at the button to see what it will undo. The latest ten changes can
be undone, until the page is reloaded or another plan is opened. A change to a train that has been changed
again since, in the **Trains** tab say, is not undone, so the later change is kept. A start or end time
that was extended automatically stays as it is.

### Loco drivers required

When **Expected loco drivers** is set under **Settings › General**, a strip of bars follows the
graphs' time axis — above them with a horizontal time axis, to their left with a vertical one. Each
bar shows how many loco drivers are needed at that time, on the busiest session:

- every train and shunting task needs a driver from its first arrival to its last departure,
  including its stops along the way;
- a driver on a **duty** is also tied up between the trains the duty works — waiting, or walking to
  the next one — and before the first train or after the last one, when the duty's start or end time
  has been set to reach beyond them.

The bars are coloured against the number you expect: red when more drivers are needed than
expected, green when exactly that many, yellow when one or two are spare and grey when three or more
are. A line marks the expected number. Point at a bar to see its times and count.

### Start and end time
The graph displays the timeframe defined in **Settings > General**. 
A special option makes the graph shows a full day from 00:00 to 24:00 for continous operation. 
A train whose timing continues past
midnight wraps around and continues from 00:00 at the start of the axis.
