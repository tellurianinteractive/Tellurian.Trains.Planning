Fanen **Grafisk køreplan** tegner en togtegning (tid–vejdiagram) for de
køreplansstrækninger, du vælger.

### Valg af, hvad der skal vises

Afkryds en eller flere **køreplansstrækninger**, der skal tegnes. Hver valgt strækning tegnes som sin egen
graf. Strækningerne kommer fra fanen **Strækninger**; hvis ingen er defineret, er der intet at tegne.

#### Visning af den ene halvdel

Når et **delepunkt** er angivet under **Indstillinger › Generelt**, vises en vælger **Vis** med
**Hele grafen**, **Første halvdel** og **Sidste halvdel**. Første halvdel løber fra driftens start
til delepunktet; sidste halvdel fra delepunktet til driftens slutning. Vælger du en halvdel, tegnes kun den del af
døgnet, hvilket gør grafen læsbar på mindre skærme – især med lodret tidsakse.
Vælgeren er skjult, når der ikke er angivet noget delepunkt.

### Kopiering af tog

**Kopiér tog** kopierer de tog, du vælger. Angiv det antal minutter, kopien forskydes med –
positivt er senere, negativt tidligere – og hvert valgt tog kopieres én gang.

Afkryds **Modsat retning?**, og kopien kører i stedet samme rute baglæns, fra hvor toget
sluttede, til hvor det begyndte. Alle køretider og alle ophold bevares, forberedelses- og afslutningstiderne
følger kopien til dens egne ender, og den får et nummer fra den modsatte retnings nummerrække. Minutterne
regnes derefter fra det kopierede togs sidste afgang, så de angiver, hvor længe efter at toget
er stillet væk, returkørslen kører.

Afkryds **Gentag?** under **Gentag tog** for at lave en serie i stedet for en enkelt kopi: den første kopi
laves ved den forskydning, du angav, og en mere for hvert interval, indtil en kopi ville afgå efter sluttidspunktet.
Det er den samme gentagelse som ved tilføjelse af et tog, men på et tog, der allerede findes – så
det første tog kan justeres, til det kører, som det skal, før resten kopieres fra det.

En kopi, der ville køre uden for planens start- og sluttidspunkt, laves ikke.

### Aflæsning af grafen

Stationerne fordeles langs den ene akse og tiden langs den anden; hvert tog er en skrå linje, farvet
efter sin kategori. Orientering, afstand og etiketter styres fra
**Indstillinger › Grafisk køreplan**.

### Valg af et tog

Klik på et togs linje eller etiket for at vælge det. Det valgte tog tegnes bredere og oven på de andre
tog, som tones ned. Det bliver valgt i alle viste grafer, og også på fanen **Tog**. Klik på en tom del af
grafen, eller tryk på **Esc**, for at fjerne valget.

Dobbeltklik på et tog for at åbne det på fanen **Tog**, med toget foldet ud og rullet frem. Når fanen
**Tog** er åben ved siden af grafen i **Arbejdsområde**, vises toget der i stedet, og grafen bliver
stående.

Vælger du en konflikt om et tog på listen **Konflikter**, bliver det tog også valgt.

### Ændring af tider i grafen

Det valgte tog har en lille firkant, et **håndtag**, ved hver af sine ankomst- og afgangstider i grafen,
også ved den første ankomst (når lokoføreren møder ind) og den sidste afgang (når tjenesten slutter). Et
ankomsthåndtag sidder lige før sin tid og et afgangshåndtag lige efter, så et tog, der passerer en
station, har to håndtag side om side. Træk et håndtag langs tidsaksen for at ændre den tid i hele
minutter. Mens du trækker, tegnes det ændrede tog stiplet, og den nye tid vises ved siden af håndtaget;
intet ændres, før du slipper. Tryk **Esc**, mens du trækker, for at annullere.

- Træk en **afgang**, og den afgang og alle senere tider for toget flyttes lige meget, også den sidste
  afgang.
- Træk en **ankomst**, og den ankomst og alle tidligere tider flyttes lige meget, også den første
  ankomst.
- Træk den **første ankomst**, og kun tjenestens start ændres.
- Træk den **sidste afgang**, og kun tjenestens slut ændres.

En afgang kan ikke trækkes til før togets ankomst til samme station, og en ankomst ikke til efter
afgangen. En ændring, der ville føre toget uden for planens start- og sluttid, foretages ikke, medmindre
**Udvid plantider automatisk?** er markeret under **Indstillinger › Generelt**.

Træk det valgte togs linje, væk fra håndtagene, for at flytte hele toget. Alle togets tider flyttes det
samme antal minutter, også tjenestens start og slut. Mens du trækker, tegnes det flyttede tog stiplet, og
dets nye første afgang vises ved markøren; intet ændres, før du slipper, og **Esc** annullerer. Et
almindeligt klik på linjen vælger stadig toget, og et dobbeltklik åbner det stadig. En flytning, der ville
føre toget uden for planens start- og sluttid, foretages ikke, på samme vilkår som en ændret tid.

**Fortryd** i værktøjslinjen, eller **Ctrl+Z**, mens grafen har fokus (klik i den først), fortryder den
seneste ændring af tider foretaget i grafen, en trukket tid eller et flyttet tog; peg på knappen for at se, hvad den fortryder. De ti seneste ændringer
kan fortrydes, indtil siden genindlæses eller en anden plan åbnes. En ændring af et tog, der er blevet
ændret igen siden, for eksempel på fanen **Tog**, fortrydes ikke, så den senere ændring bevares. En start-
eller sluttid, der blev udvidet automatisk, forbliver, som den er.

### Togets menu

Højreklik på et tog for at åbne dets menu; toget bliver også valgt. Når et tog er valgt, åbner et
højreklik på en tom del af grafen også dets menu, og det gør **Shift+F10** og menutasten også, når grafen har
fokus. Piletasterne flytter mellem punkterne, og **Esc**, **Tab** eller et klik uden for menuen lukker den.
Grafen har derefter fokus igen, så dens taster virker med det samme.

- **Rediger** åbner toget på fanen **Tog**, ligesom et dobbeltklik.
- **Dupliker…** åbner **Kopiér tog** med toget allerede valgt, så du kun skal angive forskydningen,
  retningen og eventuelle gentagelser.
- **Slet** sletter toget, når du har bekræftet det. Punktet kan ikke vælges, mens toget bruges af et
  materielomløb eller en førertjeneste; peg på det for at se hvorfor.
- Under **Kategori** vælger du togets kategori; den nuværende kategori vises med fed skrift.

Duplikering, sletning og ændring af kategori fortrydes ikke med **Fortryd**.

### Krævede lokoførere

Når **Forventet antal lokoførere** er angivet under **Indstillinger › Generelt**, følger en række søjler
graferne tidsakse – over dem med vandret tidsakse, til venstre for dem med lodret. Hver
søjle viser, hvor mange lokoførere der er brug for på det tidspunkt, på den travleste køresession:

- hvert tog og hver rangeropgave kræver en fører fra sin første ankomst til sin sidste afgang,
  inklusive opholdene undervejs,
- en fører i en **tjeneste** er også bundet mellem de tog, tjenesten kører – venter eller går til
  det næste – og før det første tog eller efter det sidste, når tjenestens start- eller sluttidspunkt
  er sat til at række ud over dem.

Søjlerne farves efter det antal, du forventer: røde, når der er brug for flere førere end
forventet, grønne, når præcis så mange, gule, når en eller to er til overs, og grå, når tre eller flere
er til overs. En streg markerer det forventede antal. Peg på en søjle for at se dens tider og antal.

### Start- og sluttidspunkt

Grafen viser den tidsramme, der er defineret i **Indstillinger › Generelt**.
En særlig mulighed får grafen til at vise et helt døgn fra 00:00 til 24:00 ved uafbrudt drift.
Et tog, hvis tider fortsætter efter midnat, ombrydes og fortsætter fra 00:00 i begyndelsen af aksen.
