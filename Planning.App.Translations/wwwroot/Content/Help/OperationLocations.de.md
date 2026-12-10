Der Reiter **Betriebsstellen** beschreibt die betrieblichen Orte deiner Bahn – die Bahnhöfe und anderen
Stellen, an denen Züge fahren, halten oder gesteuert werden, samt ihren Gleisen.

### Wie wähle ich die Art einer Betriebsstelle?

1. **Signalgesteuert**: wenn sie **unbesetzt** ist und durch **Signale** von einem benachbarten **Bahnhof** gesteuert wird, lege **gesteuert von** fest.
   Es ist eine **Abzweigstelle**, an der mehr als zwei Streckenabschnitte zusammentreffen, eine **Kreuzungsstelle**, bei der du
   **Züge können kreuzen?** anhakst, beides oder keines von beidem – ein dazwischenliegender **Blockposten**.
2. **Industriegebiet**: wenn es **unbesetzt** und **nur für Güter** ist. Kann als **gesteuert von** einem benachbarten **Bahnhof** definiert werden und einen **Schlüssel** zum Auf-/Abschließen haben, siehe *Schlüssel* unten.
3. **Bahnhof**: Kann wahlweise **besetzt** sein. Ein Bahnhof kann als **Schattenbahnhof** bestimmt werden.
   Ist er unbesetzt, kann ein Bahnhof als **gesteuert von** einem benachbarten **Bahnhof** definiert werden und einen **Schlüssel** zum Auf-/Abschließen haben, siehe *Schlüssel* unten.
4. **Sonstige**: nicht **besetzt**, nicht durch **Signale** gesteuert, muss aber im Fahrplan stehen, als betrieblicher Ort der Art:

Ein unbesetzter Bahnhof, ein Industriegebiet oder eine signalgesteuerte Abzweig- oder Kreuzungsstelle, die von einem besetzten Bahnhof **gesteuert**
wird, wird vom Fahrdienstleiter dieses Bahnhofs bedient, als wäre sie seine eigene: Ihre Züge stehen auf der
Zugmeldeliste dieses Bahnhofs. Ein Blockposten teilt die Strecke nur in Abschnitte. Hake **Züge können
kreuzen?** selbst an: Die Gleise können das nicht erkennen, denn eine Abzweigstelle hat zwei, gleichgültig ob Züge kreuzen können. Wo niemand eine unbesetzte Stelle steuert, ist sie nur Teil der Strecke zwischen
den Fahrdienstleitern, und Züge können sich dort nicht begegnen. Siehe *Fahrdienstabschnitte* im Reiter **Strecken**.

#### Gleise einer Betriebsstelle

Die hier definierten Gleise werden bei der Planung der Zughalte an Betriebsstellen verwendet.
- Eine Betriebsstelle **muss** mindestens ein **Fahrplangleis** haben.
- Die Gleiszuweisung für Züge wird validiert, sodass ein Gleis nur von einem Zug gleichzeitig belegt sein kann.

Jedes Gleis kann eine **Höchstgeschwindigkeit** in Maßstabs-km/h haben. Ein Zug, der auf dem Gleis ankommt
oder von ihm abfährt, fährt die Länge des Gleises mit höchstens dieser Geschwindigkeit, sodass ein langsames
Nebengleis länger dauert als ein Hauptgleis; die Hälfte der Zeit zählt vor dem Halt, die Hälfte danach. Lass
das Feld leer, wo das Gleis keine eigene Grenze hat. Neue Züge, **Zeiten aktualisieren** und das Verlegen
eines Zuges auf ein anderes Gleis verwenden sie.

#### Bahnsteige

Wo eine Stelle **Reisende** austauscht, hat jedes Gleis auch eine **Bahnsteiglänge** in Metern, mit einer
Dezimalstelle. Eine Länge über null bedeutet, dass es am Gleis einen Bahnsteig gibt; null bedeutet, dass keiner da ist, und
Reisende dort weder ein- noch aussteigen können. Die Spalte wird nur angezeigt, wo Reisende ausgetauscht werden,
da ein Bahnsteig anderswo nichts bedeutet.

Ein neuer Personenzug wird an jeder Stelle, an der er **hält**, auf ein Gleis mit Bahnsteig gestellt – bevorzugt auf das **Hauptgleis**
unter ihnen. Wo die Stelle keinen Bahnsteig hat und wo der Zug nur durchfährt, nimmt er
das Hauptgleis wie jeder andere Zug. Das geschieht an einer Stelle, die keine Reisenden austauscht:
Der Zug steht dort, ohne etwas auszutauschen, und genau das ist eine Begegnung oder ein
Überholen.

Hakst du **Reisende?** für eine Stelle an, deren Gleise noch keine Bahnsteige haben, erhält jedes Gleis
einen Bahnsteig von einem Meter, den du anschließend anpasst. Dasselbe geschieht beim ersten Öffnen mit einem Plan, der vor der Einführung der Bahnsteiglängen angelegt oder importiert wurde: Jedes Gleis einer Stelle, die Reisende austauscht, erhält einen
Meter, sodass der Plan genau wie zuvor weiterfunktioniert, und du kürzt oder leerst die Gleise, die in Wahrheit
keinen Bahnsteig haben. Eine Stelle, an der bereits ein Bahnsteig erfasst ist, bleibt unberührt, ebenso ein
Gleis, das du einer solchen Stelle hinzufügst: Du legst selbst fest, ob dieses Gleis einen Bahnsteig hat.

Ein Personenzug, der zum Austausch von Reisenden an einem Gleis ohne Bahnsteig hält, wird unter
**Konflikte** aufgeführt, und du entscheidest, welche von zwei Möglichkeiten es ist: Gib dem Gleis eine Bahnsteiglänge, oder leere
die Felder **An** und **Ab** des Haltes im Reiter **Züge**, was besagt, dass der Zug dort nur steht,
ohne etwas auszutauschen. Nichts wird für dich berichtigt, da nur du weißt, was zutrifft. Hat eine Stelle nur an einem Gleis einen
Bahnsteig – die übliche Anordnung in einem kleinen Bahnhof –, können zwei sich dort begegnende Personenzüge
ihn nicht beide haben, und der, der ihn nicht hat, wird gemeldet. Die ganze Prüfung kann unter
**Einstellungen › Validierung** abgeschaltet werden.

#### Auf welches Gleis ein Zug gestellt wird

Hat eine Stelle mehr als ein Gleis und eine Weiterfahrtmöglichkeit, kann jedes Gleis angeben, für welchen Weg
durch die Stelle es gilt: die **vorherige** Stelle, von der ein Zug kommt, die **nächste**, zu der er weiter
fährt, oder beides. Hakst du **beide Richtungen** an, gilt dasselbe Gleis auch für Züge in der Gegenrichtung.
Angeboten werden nur die Stellen, die von hier über einen Streckenabschnitt erreicht werden, sodass ein Gleis nur für einen
Weg benannt werden kann, den ein Zug tatsächlich nehmen kann.

Das braucht eine **zweigleisige Strecke**: Gib einem Gleis die vorherige und nächste Stelle der einen Richtung und dem anderen Gleis
dasselbe Paar umgekehrt, lass beide Richtungen ohne Haken, und jede Richtung erhält
ihr eigenes Gleis. Lässt du die Spalten leer, ändert sich gegenüber früher nichts.

Ein neuer Zug wird auf das Gleis gestellt, das am besten zu seinem Laufweg passt. Ein Gleis, das genau benennt, woher der Zug
gekommen ist und wohin er weiterfährt, schlägt eines, das nur eines von beiden benennt, und das wiederum schlägt ein Gleis,
das nichts benennt; ein Gleis, das für eine Stelle benannt ist, die der Zug nie berührt, wird gar nicht verwendet, es sei denn, jedes
Gleis der Stelle ist so, und dann steht der Zug trotzdem auf dem besten davon. Passen zwei Gleise
gleich gut zum Laufweg, nimmt ein Personenzug, der **hält**, ein Gleis mit Bahnsteig, und ein Zug, der
**durchfährt** – und jeder Zug ohne Reisende zum Austausch –, nimmt das Hauptgleis. Es werden nur Gleise im
Fahrplan berücksichtigt, solange es eines gibt.

Die Spalten werden nur angezeigt, wo es eine Wahl zu treffen gibt. Nichts geht verloren, wo sie
ausgeblendet sind: Reduzierst du eine Stelle auf ein Gleis, ist das, wofür die Gleise benannt waren, wieder da, sobald
du ein weiteres hinzufügst. Löschst du eine Stelle, werden die Gleise freigegeben, die für Züge von und zu ihr benannt waren.

#### Wo können Züge sich begegnen/überholen?

- In einem **besetzten** Bahnhof.
- An einer unbesetzten **signalgesteuerten Stelle**.

#### Wo Züge halten

Die Art der Stelle entscheidet, ob ein Zug halten darf, zusätzlich zu deiner Einstellung jedes Haltes.
- Du legst fest, ob eine Betriebsstelle **Reisende** und/oder **Fracht** austauscht:
- Ein **Schattenbahnhof** tauscht immer beides aus, was die beiden Felder auch sagen, weil er für
  alles jenseits der modellierten Anlage steht – daher werden die Felder bei einem angehakt und deaktiviert angezeigt.

Ein Zug braucht außerdem etwas zum Austauschen. Ein Personenzug hält nur dort, wo **Reisende** ausgetauscht werden, und
ein Güterzug nur dort, wo **Fracht** ausgetauscht wird.
Ein gemischter Zug mit Personen- und Güterwagen kann an Betriebsstellen halten, die **Reisende** und/oder **Fracht** austauschen.

Wo ein Zug nicht halten kann, sind seine Felder An und Ab im Reiter **Züge** geleert und
nicht anhakbar. Nichts geht verloren: Schaltest du den Austausch wieder ein, sind alle zuvor geplanten Halte
wieder da.

### Mit der Liste arbeiten

Die Liste zeigt Signatur, Name, Art, Eigentümer jeder Stelle, ob sie ein Schattenbahnhof ist (Endstelle für externe Bahnhöfe), und wie
viele Gleise sie hat. Für jede Zeile kannst du:

- **Info** – alle Angaben ansehen, einschließlich der Gleise, schreibgeschützt.
- **Bearbeiten** – ein Formular an Ort und Stelle mit den Feldern für die Art der Stelle öffnen.
- **Löschen** – die Stelle entfernen. Zuerst wird dir alles gezeigt, was das Löschen ändern würde, und
  du bestätigst oder brichst ab. Züge, die dort halten, verlieren diese Halte: Ein durchfahrender Zug
  fährt nun geradewegs vorbei, und einer, der dort beginnt oder endet, beginnt oder endet nun an seinem nächsten bzw. vorherigen
  Halt. Liegt die Stelle zwischen genau zwei Nachbarn, werden ihre zwei Streckenabschnitte durch einen ersetzt, der
  die Nachbarn verbindet (so lang und mit derselben Fahrzeit wie beide zusammen), und die Fahrplanabschnitte
  durch sie laufen stattdessen darüber. Das Löschen wird abgelehnt, mit aufgelisteten Gründen,
  solange ein Fahrzeugumlauf, ein Lokführerdienst oder ein Wagenstrom dort beginnt oder endet oder solange ein Zug
  einen nicht zusammenhängenden Laufweg erhielte – einen, der dort umkehrt oder als
  Abzweigstelle durchfährt.

**Neu hinzufügen** fragt zuerst nach der Art (Bahnhof, signalgesteuert oder sonstige Stelle) und öffnet dann
das Bearbeitungsformular für diese Art. Eine neue Stelle wird gespeichert, sobald ihr Name und eine eindeutige Signatur ausgefüllt sind.

#### Anweisungen

Ein **Bahnhof** oder **Industriegebiet** hat ein Feld für **Anweisungen**, in Markdown geschrieben und neben einer Live-Vorschau angezeigt. Es dient dazu, wie *diese* Stelle bei *diesem* Treffen betrieben wird: welche Gleise wofür genutzt werden, wie
das Rangieren organisiert ist und was die Triebfahrzeugführer und die Besetzung der Stelle sonst wissen müssen. Wie
die Stelle allgemein betrieben wird und jede sonstige Beschreibung davon hat der Eigentümer zu liefern; das
gehört nicht hierher.

Das Feld wird nicht angezeigt, wo es nichts anzuweisen gibt: Züge fahren an einer signalgesteuerten
Stelle nur vorbei, und an einer sonstigen Stelle arbeitet niemand, sodass ein Zug dort tut, was sein Halt sagt, und nicht mehr.

#### Gleise bearbeiten

Das Bearbeitungsformular listet die Gleise der Stelle auf, die du hinzufügen, bearbeiten und löschen kannst. Ein Gleis kann nur
gelöscht werden, solange kein Zug darauf verweist; andernfalls ist seine Löschschaltfläche deaktiviert und zeigt, wie viele
Züge es nutzen. Weise diese Bahnhofshalte zuerst neu zu oder entferne sie.

### Bahnhöfe und Regionen

Ein Bahnhof kann mit einer oder mehreren **Regionen** aus dem Regionskatalog der Anlage verknüpft werden (verwaltet im Reiter
**Regionen**). Das dient hauptsächlich Schattenbahnhöfen, die externe Bahnhöfe oder Regionen
jenseits der modellierten Bahn darstellen. Hat die Anlage noch keine Regionen, kannst du die Standardmenge aus dem Formular hinzufügen.

### Umsteigebahnhöfe

Wird das Treffen mit **Fahrkarten** betrieben – unter **Einstellungen › Allgemein** eingeschaltet –, sind manche
Bahnhöfe die Orte, an denen ein Reisender einen Zug verlässt und mit dem nächsten weiterfährt. Hake **Umsteigebahnhof?**
an jedem davon an.

Mehr muss nicht geplant werden. Ein Personenzug, der an einem solchen **hält**, wird bei der Ankunft angewiesen, *umsteigende
Reisende hier auszutauschen*. Ein Zug, der nur vorbeifährt, übergibt niemanden, und ein Güterzug hat niemanden zu übergeben, sodass
beide keinen Hinweis erhalten.

Die Umsteigebahnhöfe können auch im Heft mit den allgemeinen Anweisungen aufgeführt werden, indem du `<Interchanges/>` in
einer eigenen Zeile in den ständigen Anweisungen unter **Einstellungen › Information** schreibst. Sie werden dort gedruckt, wo
du das Tag platzierst, und sonst nirgends.

Der Haken wird nur angeboten, wo er etwas bedeutet: Das Treffen muss Fahrkarten verwenden, und der Bahnhof muss
**Reisende** austauschen. Schaltest du die Fahrkarten aus, bleiben die Markierungen erhalten, genau wie ein Schlüssel – in der Zwischenzeit wird
nichts daraus abgeleitet, und schaltest du die Fahrkarten wieder ein, sind die Umsteigebahnhöfe sofort wieder da.

### Schlüssel

Wo Fracht ausgetauscht wird, aber niemand im Dienst ist – ein unbesetzter Bahnhof oder ein Industriegebiet –, sind die
Weichen meist mit Vorhängeschlössern gesichert, und der Schlüssel wird in einem besetzten Bahnhof an der Strecke aufbewahrt. Setze **Schlüssel hinterlegt in**
auf diesen Bahnhof und gib dem Schlüssel einen Namen, wenn der Bahnhof mehr als einen aufbewahrt.

Mehr muss nicht geplant werden. Ein Güterzug, der im schlüsselhaltenden Bahnhof hält und später an der Stelle hält,
die der Schlüssel aufschließt, wird bei seiner Abfahrt vom schlüsselhaltenden Bahnhof angewiesen, *Schlüssel A1
zum Aufschließen von Bruket abzuholen*; hält er auf dem Rückweg das nächste Mal in diesem Bahnhof, wird er bei der Ankunft angewiesen, *Schlüssel
A1 von Bruket abzugeben*. Ein Zug, der an beiden Stellen nur vorbeifährt, erhält keinen Hinweis, da er nichts aufschließt.

Der Schlüssel wird beim letzten Halt im aufbewahrenden Bahnhof vor der Arbeit geholt und beim ersten
danach zurückgegeben, sodass ein Zug, der dort zweimal hält, nicht gebeten wird, den Schlüssel für einen zusätzlichen Besuch mitzuführen.

Ein Schlüssel hat nur Bedeutung, solange beide Enden zutreffen. Markierst du die Stelle selbst als besetzt oder nimmst du die
Besetzung vom Bahnhof, der den Schlüssel aufbewahrt, gilt der Schlüssel nicht mehr: Es werden keine Hinweise daraus erzeugt, und
**Konflikte** sagt, welche der beiden Änderungen das bewirkt hat. Der Schlüssel selbst bleibt erhalten, er wird nicht verworfen, sodass das Rückgängigmachen
dieser Änderung ihn sofort zurückbringt – und er bleibt im Formular, wo du ihn auf einen anderen
Bahnhof richten oder ganz leeren kannst.

#### Rangierloks

Ein Bahnhof, ein Industriegebiet oder eine sonstige Stelle kann **Rangierloks** haben: Lokomotiven, die dort für
das nötige Rangieren der Stelle stationiert sind. Öffne die Stelle mit **Bearbeiten** und klicke unter
**Rangierloks** auf **Rangierlok hinzufügen**. Gib für jede Betreiber, Nummer, Klasse und Traktionsart an, und wenn du möchtest, eine Bemerkung. Eine
Rangierlok hat keinen Umlauf und wird nie auf einen Zug gestellt. Sie ist in jeder Fahrrunde da, daher dürfen ihr Betreiber und
ihre Nummer von keinem anderen Fahrzeug verwendet werden; eine bereits vergebene Nummer wird abgelehnt.

Wer eine Rangierlok mitbringt, ihre DCC-Adresse und ihre Einheitennummer werden im Reiter **Fahrzeugbesitzer** erfasst, wie bei
jeder Lokomotive. Eine signalgesteuerte Stelle kann keine Rangierloks haben, daher kann eine Stelle mit Rangierloks nicht
in eine solche geändert werden. Wird eine Stelle gelöscht, werden auch ihre Rangierloks gelöscht, worüber du vor der Bestätigung informiert wirst.

### Zugleiter

Eine Nebenbahn wird oft von einem **Zugleiter** statt von einem Bahnhof aus bedient: An den Betriebsstellen
entlang der Strecke ist niemand im Dienst, und der Lokführer ruft den Zugleiter an, um die **Ankunft zu
melden** und um **Erlaubnis zur Weiterfahrt** bis zur nächsten Betriebsstelle zu bitten. Der Zugleiter sitzt
entweder in einem **besetzten Bahnhof** oder an einem **eigenen Arbeitsplatz**.

Die Zugleiter des Treffens werden unter **Zugleiter** unterhalb der Liste der Betriebsstellen erfasst: jeder
mit **Name**, **Telefonnummer** und dem Bahnhof, in dem er **sitzt**, oder mit eigenem Arbeitsplatz. Ein
Zugleiter, der ohne eigene Nummer in einem Bahnhof sitzt, ist unter der Nummer des Bahnhofs erreichbar.
Danach wird jede Betriebsstelle, die er bedient, mit **Bearbeiten** geöffnet und der Zugleiter unter
**Bedient von Zugleiter** gewählt. Das geht bei einem unbesetzten Bahnhof, einem Industriegebiet und einer
signalgesteuerten Abzweig- oder Kreuzungsstelle, also an denselben Stellen, die von einem Bahnhof
**gesteuert** werden können, aber nicht bei einer Blockstelle. Für dieses Treffen ersetzt es **Gesteuert
von**; was für die Anlage gilt, bleibt für andere Treffen erhalten.

Was daraus folgt:

- Die Dienstbücher der Lokführer sagen an jeder Betriebsstelle, die der Zugleiter bedient, dass die Ankunft
  zu melden und um Erlaubnis zur Weiterfahrt zu bitten ist, mit der Nummer des Zugleiters, wo immer der Zug
  dort steht: bei einem Halt und auch dort, wo er ohne Halt wartet. Ein Zug, der ohne Halt und mit gleicher
  Ankunfts- und Abfahrtszeit durchfährt, erhält stattdessen einen Hinweis: Durchfahrt melden und um Erlaubnis
  zur Weiterfahrt bitten.
- Auch an dem Bahnhof, an dem die Nebenbahn beginnt, ruft der Lokführer den Zugleiter an: um Erlaubnis vor
  der Fahrt auf die Nebenbahn, und um beim Verlassen der Nebenbahn die Ankunft oder Durchfahrt zu melden.
  Nicht, wenn der Zugleiter in genau diesem Bahnhof sitzt oder in dem Bahnhof, der ihn fernsteuert; dann
  lässt der Fahrdienstleiter dort den Zug zu. Haltepunkte und Blockposten dazwischen erhalten keine solchen
  Hinweise. Auch diese Anrufe stehen auf der Liste des Zugleiters.
- Eine Rangieraufgabe an einer Betriebsstelle, die der Zugleiter bedient, hat mit dem Zugleiter nichts zu
  tun: kein Hinweis für den Lokführer und keine Zeile auf der Liste des Zugleiters.
- Die Liste des Zugleiters zeigt die Züge wie die Zugmeldelisten der Bahnhöfe, in zwei Zeilen oder in einer,
  wie unter **Zeilen der Zugmeldeliste** auf der Registerkarte **Einstellungen** gewählt.
- Die Fahrdienstabschnitte enden an jeder Betriebsstelle, die ein Zugleiter bedient. Sie werden neu
  erzeugt, sobald für eine Betriebsstelle ein Zugleiter gewählt wird.
- Ein Zugleiter mit **eigenem Arbeitsplatz** erhält eine eigene **Zugmeldeliste**, mit seinem Namen, seiner
  Nummer, den Betriebsstellen, die er bedient, und den Bahnhöfen an den Enden seiner Strecke mit ihren
  Nummern im Kopf. Einer, der in einem Bahnhof sitzt, hat keine eigene Liste: Die Züge an seinen
  Betriebsstellen stehen auf der Liste dieses Bahnhofs, und der Kopf nennt den Zugleiter und diese
  Betriebsstellen.
- Der Bahnhof, an dem die Strecke eines Zugleiters mit eigenem Arbeitsplatz beginnt, nennt den Zugleiter
  mit seiner Nummer unter seinen Nachbarn, denn ihn ruft sein Fahrdienstleiter an. Bei einer Liste je
  Richtung steht er auf der Seite, auf der die Strecke liegt.
- Ein Zugleiter kann nur gelöscht werden, solange er keine Betriebsstelle bedient.
