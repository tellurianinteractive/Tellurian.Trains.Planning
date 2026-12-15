Der Reiter **Zugkategorien** definiert, welche Arten von Zügen du fährst und wie sie dargestellt werden.

Eine Kategorie gruppiert Züge, die eine Klassifizierung teilen – zum Beispiel Schnellzug, Nahverkehr, Güterzug oder
Rangieren. Jede Kategorie hat:

- ein **Präfix**, das in Zugnummern und Beschriftungen verwendet wird,
- eine **Farbe**, mit der die Linie des Zuges im Bildfahrplan gezeichnet wird,
- eine **Klassifizierung**, die Validierung und Sortierung beeinflusst,
- eine **Gesellschaft**, die alle Züge der Kategorie betreibt und für einzelne Züge überschrieben werden kann,
- eine **Vorbereitungszeit** und eine **Abschlusszeit** in Minuten, die für jeden neuen Zug der
  Kategorie verwendet werden,
- eine **Mindestwendezeit** zwischen ihren Zügen und den nächsten Zügen, die deren Fahrzeuge fahren,
- ein **Haltemuster**, das angibt, wo ihre Züge unterwegs halten.

Richte die benötigten Kategorien ein, bevor du sie im Reiter **Züge** Zügen zuweist, damit jeder
Zug sein Aussehen und seine Regeln von seiner Kategorie erben kann.

## Vorbereitungs- und Abschlusszeiten

Ein Zug wird einige Minuten vor der Abfahrt bereitgemacht und einige Minuten nach der
Ankunft abgestellt. Das ist echte Arbeit: In dieser Zeit sind die Fahrzeuge und der Triebfahrzeugführer gebunden, und sie wird
überall mitgezählt, wo die Anwendung nach Zusammenstößen sucht.

Die beiden hier festgelegten Zeiten werden jedem Zug gegeben, den du danach in der Kategorie anlegst. Die Schaltfläche
**Erneut anwenden** neben jeder davon gibt diese Zeit allen Zügen, die die Kategorie bereits
hat, und sagt dir, wie viele geändert wurden. Das erneute Anwenden der Vorbereitungszeit verschiebt die erste Ankunft jedes Zuges;
das erneute Anwenden der Abschlusszeit verschiebt die letzte Abfahrt jedes Zuges. Keines von beiden ändert, wo
oder wann ein Zug fährt – jede Abfahrt und Ankunft unterwegs bleibt genau, wie sie war. Die beiden sind
getrennte Aktionen, sodass du die eine ändern und die andere unverändert lassen kannst.

## Mindestwendezeit

Fahrzeuge, die mit einem Zug ankommen und mit dem nächsten abfahren, brauchen Zeit zum Wenden. Die
Mindestwendezeit ist die kürzeste Zeit von der Ankunft bis zur Abfahrt, in Schnelluhr-Minuten. Haben die
beiden Züge verschiedene Kategorien, gilt die längere ihrer Zeiten. Wo die Lok umgesetzt werden muss, zählt
auch die Zeit der Betriebsstelle für das **Umsetzen der Lok**: Die längste davon ist die nötige Zeit, sie
werden nie addiert. Null bedeutet, dass die Kategorie keine Mindestzeit hat.

Ein Gegenzug, der **so bald wie möglich** abfährt, wartet so lange, und **Automatisch erstellen** verkettet nur
Züge, die diese Zeit lassen. Sonst kannst du eine kürzere Wende planen, wirst aber beim Hinzufügen des
Zuges gewarnt, und sie wird unter **Konflikte** gemeldet. Nichts verlangt wird von einem Zug, der als der
nächste weiterfährt, von einer Rangieraufgabe oder zwischen einer Fahrrunde und der nächsten.

## Haltemuster

Das Haltemuster ist die Liste der Betriebsstellen, an denen Züge der Kategorie unterwegs halten.
Hake eine Stelle an, und die Züge halten dort; lass sie ohne Haken, und sie fahren durch. Angeboten werden nur die
Stellen, an denen Züge der Kategorie überhaupt halten könnten – einer Personenzugkategorie die Stellen,
an denen Reisende ein- und aussteigen, einer Güterzugkategorie die Stellen, an denen Wagen getauscht werden.

Das Muster ist das, wonach der Laufweg eines neuen Zuges gebildet wird. Legst du einen Zug über **Züge** an, erhält er einen Halt
an jeder angehakten Stelle, die er passiert, und fährt durch den Rest. Wo ein Zug beginnt und wo er
endet, sind immer Halte, was auch immer angehakt ist: Dort wird er bereitgemacht und abgestellt.

Hakst du nichts an, hat die Kategorie **kein Muster**, und nichts ist eingeschränkt: Ihre Züge halten
überall, wo sie abgeben können, was sie befördern, so wie Laufwege gebildet wurden, bevor es
Muster gab. Eine Kategorie, deren Züge ohne Halt fahren, richtest du ein, indem du nur die Stellen anhakst, an denen sie halten.

Ein Zug, der an einer Stelle hält, die das Muster nicht nennt, wird unter **Konflikte** gemeldet, mit
Zug, Stelle und Uhrzeit. Nichts wird für dich berichtigt, weil nur du sagen kannst, was von
beidem falsch ist: der Zug, der hält, wo er durchfahren sollte, oder das Muster, dem eine
Stelle fehlt, die seine Züge bedienen.

### Das Muster ausfüllen

**Aus den Zügen übernehmen** hakt die Stellen an, an denen die Züge halten, die die Kategorie bereits hat,
und ersetzt, was angehakt war. So wird eine Kategorie eingerichtet, sobald ihre ersten Züge geplant sind,
und es wird beim ersten Öffnen eines Plans, der vor den Haltemustern angelegt wurde, für dich erledigt: Jede
Kategorie ohne Muster erhält das, nach dem ihre Züge die ganze Zeit gefahren sind, sodass nichts gemeldet wird,
was zuvor kein Fehler war.

**Leeren** entfernt das Muster wieder und lässt die Kategorie uneingeschränkt. Beachte: Wird der Plan danach
geöffnet, wird es erneut aus den Zügen gefüllt, sodass eine Kategorie mit Zügen nicht lange
ohne Muster bleiben kann.

Eine Rangierkategorie hat kein Haltemuster. Ihre Aufgaben werden an einem Ort ausgeführt und führen nirgendwohin, sodass
es keinen Laufweg gibt, den ein Muster formen könnte.
