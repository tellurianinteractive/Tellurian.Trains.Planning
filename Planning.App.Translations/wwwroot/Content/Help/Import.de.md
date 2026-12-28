Der Reiter **Import** lädt einen Plan oder einen Teil eines Plans in die Anwendung.

### Unterstützte Dateien

- **`.json`** – ein Planungsdokument, das zuvor aus Timetable Planner gespeichert wurde.
- **`.ods` / `.xlsx`** – eine XPLN-Fahrplantabelle, die in das Planungsmodell importiert wird.
- **`.json`** – eine Anlagenzeichnung aus dem Modulzeichner oder eine Anlage, die ein anderes Programm in derselben Form
  geschrieben hat. Daraus wird ein neuer Plan mit den Betriebsstellen, Gleisen und Strecken der Anlagenzeichnung; jeder
  Streckenabschnitt erhält eine Fahrzeit aus seiner Länge.

Wähle eine Datei mit **Fahrplan öffnen**. Große Dateien (bis 50 MB) werden unterstützt.

### Eine neuere Revision der Anlagenzeichnung

Wurde der geöffnete Plan aus einer Anlagenzeichnung erstellt und öffnest du eine andere Revision derselben Anlagenzeichnung,
wählst du: den geöffneten Plan damit aktualisieren oder daraus einen neuen Plan erstellen. Beim Aktualisieren werden
neue Längen sofort übernommen, ebenso Fahrzeiten, sofern du keine eigenen eingegeben hast.

Änderungen, die Halte verschieben oder hinzufügen, stehen unter **Zu bestätigen**: ein Gleis, das entfällt, eine
Betriebsstelle anderer Art, eine, die entfällt oder zwischen zwei anderen eingefügt wird. **Prüfen** zeigt, was die
Änderung mit den Zügen macht; **Übernehmen** führt sie aus. Änderungen, die die Reihenfolge der Betriebsstellen ändern,
sind nicht übernehmbar, weil die Züge ihnen nicht folgen können; nimm sie von Hand vor. Öffnest du dieselbe Datei
erneut, wird angezeigt, was noch offen ist.

### Gleise, wie sie gezeichnet sind

Eine Anlagenzeichnung sagt auch, wie die Gleise jeder Betriebsstelle verbunden sind. Train Dispatch zeigt damit die Züge auf den
Gleisen, wie sie gezeichnet sind, und meldet, wenn ein Bahnhofsgleis von der Strecke aus nicht erreichbar ist. Dafür müssen die gezeichneten
Gleise mit dem Modulzeichner den Bahnhofsgleisen zugeordnet sein. **Gleise, die in der Anlagenzeichnung zuzuordnen sind** zeigt, was bei
jeder Betriebsstelle fehlt: planmäßige Gleise ohne Zuordnung, Gleise, zu denen keine Strecke führt, und Betriebsstellen ohne gezeichnete oder
aufgeführte Gleise. Berichtige es mit dem Modulzeichner und öffne die Anlagenzeichnung hier erneut. Bis dahin werden diese Gleise als gerade
Linien gezeigt und nicht geprüft.

### Teilimport

*Kommt*: Mit dem Teilimport kannst du auswählen, welche Teile eines Plans importiert werden.

### Importmeldungen

Nach dem Import werden etwaige Meldungen aufgelistet, gruppiert nach Schweregrad (Information, Warnung, Fehler).
Die Liste öffnet sich automatisch, wenn Fehler vorliegen. Die Meldungen berichten über Referenzprobleme (etwa
ein Halt, der auf einen fehlenden Bahnhof verweist) und Fahrplankonflikte, sodass sie auch dann einen Blick wert sind,
wenn der Import gelingt. Diese Meldungen zeigen meist Importprobleme mit XPLN-Dateien.

Ein erfolgreicher Import wird zum aktiven Plan, und die Zusammenfassung zeigt die Anzahl der geladenen Züge, Strecken
und Bahnhöfe.
