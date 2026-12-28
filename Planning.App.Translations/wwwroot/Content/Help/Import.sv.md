Fliken **Importera** läser in en plan, eller en del av en plan, i programmet.

### Filer som stöds

- **`.json`** – ett planeringsdokument som tidigare sparats från Timetable Planner.
- **`.ods` / `.xlsx`** – ett XPLN-tidtabellskalkylblad, som importeras till planeringsmodellen.
- **`.json`** – en banritning från Modulritaren, eller en bana som ett annat program skrivit i samma form. Den blir en ny
  plan med banritningens driftplatser, spår och sträckor; varje sträcka får en gångtid utifrån sin längd.

Välj en fil med **Öppna tidtabell**. Stora filer (upp till 50 MB) stöds.

### En nyare version av banritningen

När den öppna planen gjordes från en banritning och du öppnar en annan version av samma banritning väljer du: uppdatera
den öppna planen med den, eller gör en ny plan av den. Vid uppdatering tas nya längder in direkt, och likaså gångtider,
om du inte har angett egna.

Ändringar som flyttar eller lägger till uppehåll listas under **Att bekräfta**: ett spår som tas bort, en driftplats
av en annan typ, en som tas bort eller läggs in mellan två andra. **Granska** visar vad ändringen gör med tågen;
**Gör ändringen** genomför den. Ändringar som ändrar driftplatsernas ordning kan inte göras, eftersom tågen inte kan
följa dem; gör dem för hand. Öppnar du samma fil igen listas det som återstår.

### Spår som de är ritade

En banritning talar också om hur spåren på varje driftplats hänger ihop. Train Dispatch använder det för att visa tågen på spåren
som de är ritade, och för att säga till när ett stationsspår inte kan nås från linjen. Då måste de ritade spåren vara kopplade till
stationsspåren i Modulritaren. **Spår att koppla i banritningen** visar vad som saknas för varje driftplats: tidtabellslagda spår som inte
är kopplade, spår som ingen linje leder till och driftplatser utan ritade eller upptagna spår. Rätta det i Modulritaren och öppna
banritningen här igen. Till dess visas de spåren som raka linjer och kontrolleras inte.

### Delvis import

*Kommer*: Med delvis import kan du välja vilka delar av en plan som ska importeras.

### Importmeddelanden

Efter importen listas eventuella meddelanden, grupperade efter allvarlighetsgrad (information, varning, fel).
Listan öppnas automatiskt när det finns fel. Meddelandena rapporterar referensproblem (till exempel
ett uppehåll som hänvisar till en station som saknas) och tidtabellskonflikter, så de är värda att granska även
när importen lyckas. Meddelandena visar oftast importproblem med XPLN-filer.

En lyckad import blir den aktiva planen, och sammanfattningen visar antalet tåg, sträckor
och stationer som lästs in.
