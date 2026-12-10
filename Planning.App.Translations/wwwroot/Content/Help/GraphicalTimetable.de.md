Der Reiter **Bildfahrplan** zeichnet einen Bildfahrplan (Weg-Zeit-Diagramm) für die
Fahrplanabschnitte, die du auswählst.

### Auswählen, was angezeigt wird

Hake einen oder mehrere **Fahrplanabschnitte** zum Zeichnen an. Jeder gewählte Abschnitt wird als eigene
Grafik gezeichnet. Die Abschnitte stammen aus dem Reiter **Strecken**; sind keine definiert, gibt es nichts zu zeichnen.

#### Eine Hälfte anzeigen

Ist unter **Einstellungen › Allgemein** eine **Umbruchzeit** festgelegt, erscheint eine Auswahl **Anzeigen** mit
**Ganzer Bildfahrplan**, **Erste Hälfte** und **Letzte Hälfte**. Die erste Hälfte reicht vom Betriebsbeginn
bis zum Umbruch; die letzte Hälfte vom Umbruch bis zum Betriebsende. Wählst du eine Hälfte, wird nur dieser Teil des
Tages gezeichnet, was die Grafik auf kleineren Bildschirmen lesbar hält – besonders bei senkrechter Zeitachse.
Die Auswahl ist ausgeblendet, wenn keine Umbruchzeit festgelegt ist.

### Züge kopieren

**Züge kopieren** kopiert die Züge, die du auswählst. Gib die Minuten an, um die die Kopie versetzt wird –
positiv ist später, negativ früher –, und jeder gewählte Zug wird einmal kopiert.

Hakst du **Gegenrichtung?** an, fährt die Kopie stattdessen dieselbe Strecke rückwärts, von dort, wo der Zug
endete, dorthin, wo er begann. Alle Fahrzeiten und alle Halte bleiben erhalten, die Vorbereitungs- und Abschlusszeiten
folgen der Kopie an ihre eigenen Enden, und sie erhält eine Nummer aus der Nummernreihe der Gegenrichtung. Die Minuten
werden dann ab der letzten Abfahrt des kopierten Zuges gezählt, geben also an, wie lange nach dem Abstellen dieses Zuges
die Rückleistung abfährt.

Hake unter **Züge wiederholen** **Wiederholen?** an, um statt einer einzelnen Kopie eine Serie zu erzeugen: Die erste Kopie
entsteht mit der angegebenen Versetzung, und alle weiteren je Intervall, bis eine Kopie nach der Endzeit abfahren würde.
Das ist dieselbe Wiederholung wie beim Hinzufügen eines Zuges, aber für einen bereits vorhandenen Zug – so kann
der erste Zug angepasst werden, bis er richtig fährt, bevor der Rest von ihm kopiert wird.

Eine Kopie, die außerhalb von Start- und Endzeit des Plans verkehren würde, wird nicht erzeugt.

### Den Bildfahrplan lesen

Die Bahnhöfe sind entlang der einen Achse verteilt und die Zeit entlang der anderen; jeder Zug ist eine geneigte Linie, gefärbt
nach seiner Kategorie. Ausrichtung, Abstände und Beschriftungen werden unter
**Einstellungen › Bildfahrplan** gesteuert.

### Einen Zug auswählen

Klicke auf die Linie oder die Beschriftung eines Zuges, um ihn auszuwählen. Der ausgewählte Zug wird
breiter und über den anderen Zügen gezeichnet, die abgeschwächt werden. Er ist in jedem angezeigten
Bildfahrplan ausgewählt und auch im Reiter **Züge**. Klicke auf eine leere Stelle des Bildfahrplans oder
drücke **Esc**, um die Auswahl aufzuheben.

Doppelklicke auf einen Zug, um ihn im Reiter **Züge** zu öffnen, aufgeklappt und in den sichtbaren
Bereich gerollt. Ist ein Reiter **Züge** neben dem Bildfahrplan im **Arbeitsbereich** geöffnet, wird der
Zug stattdessen dort gezeigt, und der Bildfahrplan bleibt stehen.

Wählst du in der Liste **Konflikte** einen Konflikt zu einem Zug, wird dieser Zug ebenfalls ausgewählt.

### Zeiten im Bildfahrplan ändern

Der ausgewählte Zug hat an jeder seiner Ankunfts- und Abfahrtszeiten im Bildfahrplan ein kleines Quadrat,
einen **Griff**, auch an der ersten Ankunft (wenn der Triebfahrzeugführer den Dienst beginnt) und an der
letzten Abfahrt (wenn der Dienst endet). Ein Ankunftsgriff sitzt kurz vor seiner Zeit, ein Abfahrtsgriff
kurz danach, sodass ein Zug, der einen Bahnhof durchfährt, zwei Griffe nebeneinander hat. Ziehe einen
Griff entlang der Zeitachse, um diese Zeit in ganzen Minuten zu ändern. Während du ziehst, wird der
geänderte Zug gestrichelt gezeichnet und die neue Zeit neben dem Griff angezeigt; geändert wird erst,
wenn du loslässt. Drücke beim Ziehen **Esc**, um abzubrechen.

- Ziehst du eine **Abfahrt**, verschieben sich diese Abfahrt und alle späteren Zeiten des Zuges um
  denselben Betrag, auch die letzte Abfahrt.
- Ziehst du eine **Ankunft**, verschieben sich diese Ankunft und alle früheren Zeiten um denselben
  Betrag, auch die erste Ankunft.
- Ziehst du die **erste Ankunft**, ändert sich nur der Dienstbeginn.
- Ziehst du die **letzte Abfahrt**, ändert sich nur das Dienstende.

Eine Abfahrt lässt sich nicht vor die Ankunft des Zuges im selben Bahnhof ziehen und eine Ankunft nicht
hinter dessen Abfahrt. Eine Änderung, die den Zug aus der Start- und Endzeit des Plans hinausführen würde,
wird nicht vorgenommen, es sei denn, unter **Einstellungen › Allgemein** ist **Planzeiten automatisch
erweitern?** angekreuzt.

Um den ganzen Zug zu verschieben, ziehe die Linie des ausgewählten Zuges selbst, abseits der Griffe.
Alle Zeiten des Zuges verschieben sich um dieselbe Anzahl Minuten, auch Dienstbeginn und Dienstende.
Während du ziehst, wird der verschobene Zug gestrichelt gezeichnet und seine neue erste Abfahrt neben
dem Zeiger angezeigt; geändert wird erst, wenn du loslässt, und **Esc** bricht ab. Ein einfacher Klick
auf die Linie wählt den Zug weiterhin aus, und ein Doppelklick öffnet ihn weiterhin. Eine Verschiebung,
die den Zug aus der Start- und Endzeit des Plans hinausführen würde, wird nicht vorgenommen, zu denselben
Bedingungen wie eine geänderte Zeit.

**Rückgängig** in der Werkzeugleiste oder **Strg+Z**, während der Bildfahrplan den Fokus hat (zuerst
hineinklicken), macht die letzte im Bildfahrplan vorgenommene Änderung von Zeiten rückgängig, eine gezogene Zeit oder einen verschobenen Zug; zeige auf die
Schaltfläche, um zu sehen, was rückgängig gemacht wird. Die letzten zehn Änderungen lassen sich rückgängig
machen, bis die Seite neu geladen oder ein anderer Plan geöffnet wird. Eine Änderung an einem Zug, der
seither erneut geändert wurde, etwa im Reiter **Züge**, wird nicht rückgängig gemacht, damit die spätere
Änderung erhalten bleibt. Eine automatisch erweiterte Start- oder Endzeit bleibt, wie sie ist.

### Das Menü eines Zuges

Klicke mit der rechten Maustaste auf einen Zug, um sein Menü zu öffnen; der Zug wird dabei auch
ausgewählt. Ist ein Zug ausgewählt, öffnet auch ein Rechtsklick auf eine leere Stelle des Bildfahrplans
sein Menü, ebenso **Umschalt+F10** und die Menütaste, wenn der Bildfahrplan den Fokus hat. Mit den
Pfeiltasten wechselst du zwischen den Einträgen; **Esc**, **Tab** oder ein Klick außerhalb des Menüs schließt
es. Danach hat der Bildfahrplan wieder den Fokus, sodass seine Tasten sofort wirken.

- **Bearbeiten** öffnet den Zug im Reiter **Züge**, wie ein Doppelklick.
- **Duplizieren…** öffnet **Züge kopieren** mit dem bereits gewählten Zug, sodass du nur noch den
  Versatz, die Richtung und etwaige Wiederholungen angibst.
- **Löschen** löscht den Zug, nachdem du es bestätigt hast. Der Eintrag ist nicht wählbar, solange der
  Zug von einem Fahrzeugumlauf oder einem Dienst verwendet wird; zeige darauf, um den Grund zu sehen.
- Unter **Kategorie** wählst du die Kategorie des Zuges; seine aktuelle Kategorie ist fett dargestellt.

Duplizieren, Löschen und das Ändern der Kategorie werden mit **Rückgängig** nicht rückgängig gemacht.

### Benötigte Triebfahrzeugführer

Ist unter **Einstellungen › Allgemein** **Erwartete Triebfahrzeugführer** festgelegt, folgt ein Streifen aus Balken der
Zeitachse der Grafiken – oberhalb bei waagerechter Zeitachse, links davon bei senkrechter. Jeder
Balken zeigt, wie viele Triebfahrzeugführer zu dieser Zeit benötigt werden, an der am stärksten belasteten Fahrrunde:

- Jeder Zug und jede Rangieraufgabe braucht einen Führer von der ersten Ankunft bis zur letzten Abfahrt,
  einschließlich der Halte unterwegs,
- ein Führer in einem **Dienst** ist auch zwischen den vom Dienst gefahrenen Zügen gebunden – wartend oder auf dem Weg zum
  nächsten – sowie vor dem ersten Zug oder nach dem letzten, wenn Beginn oder Ende des Dienstes
  über diese hinaus gesetzt wurde.

Die Balken werden nach der erwarteten Zahl eingefärbt: rot, wenn mehr Führer benötigt werden als
erwartet, grün bei genau dieser Zahl, gelb, wenn ein oder zwei übrig sind, und grau, wenn drei oder mehr
übrig sind. Eine Linie markiert die erwartete Zahl. Zeige auf einen Balken, um seine Zeiten und die Anzahl zu sehen.

### Start- und Endzeit

Der Bildfahrplan zeigt den unter **Einstellungen › Allgemein** festgelegten Zeitrahmen.
Eine besondere Option lässt den Bildfahrplan für durchgehenden Betrieb einen vollen Tag von 00:00 bis 24:00 zeigen.
Ein Zug, dessen Zeiten über Mitternacht hinausgehen, wird umgebrochen und setzt sich ab 00:00 am Anfang der Achse fort.
