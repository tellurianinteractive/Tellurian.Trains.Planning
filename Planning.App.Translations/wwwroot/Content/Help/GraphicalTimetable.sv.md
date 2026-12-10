Fliken **Grafisk tidtabell** ritar en tåggraf (tid–vägdiagram) för de
tidtabellssträckor du väljer.

### Välja vad som ska visas

Kryssa i en eller flera **tidtabellssträckor** att rita. Varje vald sträcka ritas som en egen
graf. Sträckorna kommer från fliken **Sträckor**; om inga är definierade finns inget att rita.

#### Visa en halva

När en **brytpunkt** är angiven under **Inställningar › Allmänt** visas väljaren **Visa** med
**Hela grafen**, **Första halvan** och **Sista halvan**. Första halvan går från trafikens början
till brytpunkten; sista halvan från brytpunkten till trafikens slut. Väljer du en halva ritas bara den delen av
dygnet, vilket gör grafen läsbar på mindre skärmar – särskilt med lodrät tidsaxel.
Väljaren är dold när ingen brytpunkt är angiven.

### Kopiera tåg

**Kopiera tåg** kopierar de tåg du väljer. Ange hur många minuter kopian förskjuts –
positivt är senare, negativt tidigare – och varje valt tåg kopieras en gång.

Kryssa i **Motsatt riktning?** så går kopian samma väg baklänges i stället, från där tåget
slutade till där det började. Alla gångtider och alla uppehåll behålls, förberedelse- och avslutstiderna
följer med kopian till dess egna ändar, och den får ett nummer ur motsatt riktnings nummerserie. Minuterna
räknas sedan från det kopierade tågets sista avgång, så de anger hur länge efter att tåget
ställts undan som returtåget ger sig av.

Kryssa i **Upprepa?** under **Upprepa tåg** för att göra en serie i stället för en enda kopia: den första kopian
görs vid den förskjutning du angav, och en till varje intervall tills en kopia skulle avgå efter sluttiden.
Det är samma upprepning som när ett tåg läggs till, men på ett tåg som redan finns – så
det första tåget kan justeras tills det går som det ska innan resten kopieras från det.

En kopia som skulle gå utanför planens start- och sluttid skapas inte.

### Läsa grafen

Stationerna placeras längs den ena axeln och tiden längs den andra. Varje tåg är en lutande linje, färgad
efter sin kategori. Orientering, avstånd och etiketter styrs från
**Inställningar › Grafisk tidtabell**.

### Välja ett tåg

Klicka på ett tågs linje eller etikett för att välja det. Det valda tåget ritas bredare och ovanpå de
andra tågen, som tonas ned. Det blir valt i alla grafer som visas, och i fliken **Tåg** också. Klicka på
en tom del av grafen, eller tryck **Esc**, för att ta bort valet.

Dubbelklicka på ett tåg för att öppna det i fliken **Tåg**, med tåget utfällt och framrullat. När
fliken **Tåg** är öppen bredvid grafen i **Arbetsyta** visas tåget där i stället, och grafen ligger kvar.

Väljer du en konflikt om ett tåg i listan **Konflikter** blir det tåget också valt.

### Ändra tider i grafen

Det valda tåget har en liten fyrkant, ett **handtag**, vid var och en av sina ankomst- och avgångstider i
grafen, också vid första ankomsten (när lokföraren börjar tjänstgöra) och sista avgången (när
tjänstgöringen slutar). Ett ankomsthandtag sitter strax före sin tid och ett avgångshandtag strax efter,
så ett tåg som passerar en station har två handtag bredvid varandra. Dra ett handtag längs tidsaxeln för
att ändra den tiden i hela minuter. Medan du drar ritas det ändrade tåget streckat och den nya tiden
visas bredvid handtaget; inget ändras förrän du släpper. Tryck **Esc** medan du drar för att avbryta.

- Dra en **avgång**, så flyttas den avgången och alla senare tider för tåget lika mycket, också sista
  avgången.
- Dra en **ankomst**, så flyttas den ankomsten och alla tidigare tider lika mycket, också första
  ankomsten.
- Dra **första ankomsten**, så ändras bara när tjänstgöringen börjar.
- Dra **sista avgången**, så ändras bara när tjänstgöringen slutar.

En avgång kan inte dras till före tågets ankomst till samma station, och en ankomst inte till efter
avgången. En ändring som skulle föra tåget utanför planens start- och sluttid görs inte, om inte
**Utöka plantider automatiskt?** är ikryssad under **Inställningar › Allmänt**.

Dra själva linjen för det valda tåget, bort från handtagen, för att flytta hela tåget. Alla tågets tider
flyttas lika många minuter, även tjänstens början och slut. Medan du drar ritas det flyttade tåget
streckat och dess nya första avgång visas vid pekaren; inget ändras förrän du släpper, och **Esc**
avbryter. Ett vanligt klick på linjen väljer fortfarande tåget, och ett dubbelklick öppnar det
fortfarande. En flyttning som skulle föra tåget utanför planens start- och sluttid görs inte, på samma
villkor som en ändrad tid.

**Ångra** i verktygsraden, eller **Ctrl+Z** medan grafen har fokus (klicka i den först), ångrar den
senaste ändringen av tider som gjorts i grafen, en dragen tid eller ett flyttat tåg; peka på knappen för att se vad den ångrar. De tio senaste
ändringarna kan ångras, tills sidan laddas om eller en annan plan öppnas. En ändring av ett tåg som har
ändrats igen sedan dess, till exempel i fliken **Tåg**, ångras inte, så att den senare ändringen behålls.
En start- eller sluttid som utökades automatiskt förblir som den är.

### Tågets meny

Högerklicka på ett tåg för att öppna dess meny; tåget blir också valt. När ett tåg är valt öppnar även ett
högerklick på en tom del av grafen dess meny, och det gör även **Shift+F10** och menytangenten när grafen har
fokus. Piltangenterna flyttar mellan punkterna, och **Esc**, **Tab** eller ett klick utanför menyn stänger
den. Grafen har sedan fokus igen, så att dess tangenter fungerar direkt.

- **Redigera** öppnar tåget i fliken **Tåg**, som ett dubbelklick.
- **Duplicera…** öppnar **Kopiera tåg** med tåget redan valt, så att du bara anger förskjutningen,
  riktningen och eventuella upprepningar.
- **Ta bort** tar bort tåget när du har bekräftat det. Punkten kan inte väljas medan tåget används av en
  fordonstur eller en förartjänst; peka på den för att se varför.
- Under **Kategori** väljer du tågets kategori; den nuvarande kategorin visas i fetstil.

Duplicering, borttagning och ändrad kategori ångras inte med **Ångra**.

### Lokförare som behövs

När **Förväntat antal lokförare** är angivet under **Inställningar › Allmänt** följer en remsa med staplar
grafernas tidsaxel – ovanför dem med vågrät tidsaxel, till vänster om dem med lodrät. Varje
stapel visar hur många lokförare som behövs vid den tidpunkten, på den mest belastade köromgången:

- varje tåg och varje växlingsuppgift behöver en förare från sin första ankomst till sin sista avgång,
  inklusive uppehållen på vägen,
- en förare i en **tjänst** är också bunden mellan de tåg tjänsten kör – väntar eller går till
  nästa – och före det första tåget eller efter det sista, när tjänstens start- eller sluttid
  har satts att sträcka sig utanför dem.

Staplarna färgas efter det antal du förväntar dig: röda när fler förare behövs än
förväntat, gröna när exakt så många, gula när en eller två är över och grå när tre eller fler
är över. En linje markerar det förväntade antalet. Peka på en stapel för att se dess tider och antal.

### Start- och sluttid

Grafen visar den tidsram som anges i **Inställningar › Allmänt**.
Ett särskilt alternativ gör att grafen visar ett helt dygn från 00:00 till 24:00 för kontinuerlig trafik.
Ett tåg vars tider fortsätter efter midnatt viker runt och fortsätter från 00:00 i början av axeln.
