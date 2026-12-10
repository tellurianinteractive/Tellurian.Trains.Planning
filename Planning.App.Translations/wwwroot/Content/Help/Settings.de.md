Im Reiter **Einstellungen** steuerst du, wie der Fahrplan der aktuellen Anlage
berechnet, gezeichnet und validiert wird.
Die Einstellungen werden im Planungsdokument gespeichert.

### Allgemein

Benenne die Anlage und lege ihr Betriebsfenster fest.
Du kannst wahlweise **nummerierte Fahrrunden** oder **Wochentage** verwenden, wenn du
an verschiedenen Fahrrunden unterschiedlichen Betrieb brauchst. Verkehren alle Züge, Umläufe und Dienste
an allen Fahrrunden gleich, musst du nichts tun – alles gilt dann standardmäßig für **alle Fahrrunden**.

**Fahrkarten verwenden** bedeutet, dass das Treffen mit Fahrkarten betrieben wird: Ein Reisender kauft eine dort, wo die
Reise beginnt, und fährt damit. Ist dies gesetzt, kannst du im Reiter **Betriebsstellen** die
Bahnhöfe markieren, an denen Reisende den Zug wechseln. Diese Umsteigebahnhöfe erscheinen dann als Ankunftshinweis in den
Lokführerdiensten und können im Heft mit den allgemeinen Anweisungen aufgeführt werden.

Berichte werden in der **Standardsprache** der Anlage gedruckt: der ersten Sprache ihres Standardlandes,
unabhängig davon, in welcher Sprache du selbst arbeitest. **Berichte in lokalen Sprachen drucken** druckt stattdessen jeden Lokführerdienst in der Sprache
der Gesellschaft, die ihn fährt, jede Umlaufkarte in der Sprache der Gesellschaft des Fahrzeugs und die Zugmeldeliste
jedes Bahnhofs in der Sprache des Landes des Bahnhofs; die Zugmeldeliste eines Zugleiters erscheint in der
Sprache des Landes der ersten Betriebsstelle, die er bedient.
Alles ohne eine solche Sprache behält die Standardsprache.

**Zeilen der Zugmeldeliste** legt fest, wie die Zugmeldelisten der Bahnhöfe und Zugleiter einen Zug
zeigen, der ankommt und abfährt. **Zwei Zeilen**, die Voreinstellung, gibt ihm eine Zeile für die Ankunft
und eine für die Abfahrt, ob er hält oder nicht, sodass die Züge dazwischen zeitlich an ihrem Platz
stehen. **Kompakt** gibt ihm eine Zeile zur Abfahrtszeit, ohne Ankunftszeit. Ein Zug, der an diesem Ort
beginnt oder endet, hat in beiden Fällen eine Zeile.

### Fahrrunden & Tage

In manchen Planungsszenarien ist es nützlich, die Fahrrunden/Tage wählen zu können, an denen gefahren wird.
Du kannst verkehrende Fahrrunden/Tage festlegen für:
- Züge, zum Beispiel einen Zug, der Fahrrunde 1–3 fährt, und einen anderen, der 4–6 fährt.
- Fahrzeuge, zum Beispiel zwei- oder dreitägigen Umlauf von Lokomotiven.
- Dienste, wenn sich die Aufgaben je Fahrrunde unterscheiden.

### Zeit & Geschwindigkeit

Lege die Schnelluhr-Geschwindigkeit fest und ordne Geschwindigkeitsklassen Maßstabs- und Realgeschwindigkeiten zu. Die Standardzeiten der
Bahnhöfe (Mindesthalt, Lokumlauf, Zugfreigabe) werden bei der Berechnung der Zeiten für
Bahnhöfe verwendet, die sie nicht selbst überschreiben.

### Validierung

Wähle, welche Prüfungen laufen und welche Schwellenwerte sie verwenden. Schaltest du eine Prüfung aus, werden ihre
Meldungen unterdrückt, ohne die zugrunde liegenden Daten zu entfernen.

### Bildfahrplan

Die **Gemeinsamen Einstellungen** steuern, was die Grafik zeigt – die Ausrichtung der Zeitachse und welche
Beschriftungen (Ankunfts-/Abfahrtsminuten, Zugkategorie, Gesellschaft) gezeichnet werden. Sie gelten sowohl am Bildschirm
als auch im gedruckten Bericht. Beachte: Wenn Züge über 24:00 hinaus fahren, werden sie umgebrochen und setzen sich ab 00:00 fort.

Darunter enthalten die Blöcke **am Bildschirm** und **gedruckter Bericht** dieselben Arten von Abständen für
jeden der beiden: Bildschirmabstände sind in Pixeln, Druckabstände in Millimetern Papier angegeben. Die Druckmaße sind maßstabsgetreu,
sodass gedruckte Grafiken verglichen und gemessen werden können; die Seitenzahl ergibt sich daraus.

### Integration

*Kommt*: API-Schlüssel und Einstellungen für die Anbindung externer Dienste, etwa der Module Registry.
