Fanen **Grafisk ruteplan** tegner en togtegning (tid–veidiagram) for de
ruteplanstrekningene du velger.

### Velge hva som vises

Kryss av én eller flere **ruteplanstrekninger** som skal tegnes. Hver valgte strekning tegnes som sin egen
graf. Strekningene kommer fra fanen **Strekninger**; hvis ingen er definert, er det ingenting å tegne.

#### Vise den ene halvdelen

Når et **delepunkt** er angitt under **Innstillinger › Generelt**, vises en velger **Vis** med
**Hele grafen**, **Første halvdel** og **Siste halvdel**. Første halvdel går fra driftens start
til delepunktet; siste halvdel fra delepunktet til driftens slutt. Velger du en halvdel, tegnes bare den delen av
døgnet, noe som holder grafen lesbar på mindre skjermer – særlig med loddrett tidsakse.
Velgeren er skjult når ingen delepunkt er angitt.

### Kopiere tog

**Kopier tog** kopierer togene du velger. Angi antall minutter kopien forskyves med –
positivt er senere, negativt tidligere – og hvert valgte tog kopieres én gang.

Kryss av **Motsatt retning?**, så kjører kopien i stedet samme vei baklengs, fra der toget
sluttet til der det begynte. Alle kjøretider og alle opphold beholdes, forberedelses- og avslutningstidene
følger kopien til dens egne ender, og den får et nummer fra motsatt retnings nummerrekke. Minuttene
regnes deretter fra det kopierte togets siste avgang, så de sier hvor lenge etter at toget
er satt bort returkjøringen går.

Kryss av **Gjenta?** under **Gjenta tog** for å lage en serie i stedet for én enkelt kopi: den første kopien
lages med forskyvningen du oppga, og én til for hvert intervall helt til en kopi ville gå etter sluttidspunktet.
Det er den samme gjentakelsen som når et tog legges til, men på et tog som allerede finnes – slik at
det første toget kan justeres til det går som det skal før resten kopieres fra det.

En kopi som ville gå utenfor planens start- og sluttidspunkt, lages ikke.

### Lese grafen

Stasjonene fordeles langs den ene aksen og tiden langs den andre; hvert tog er en skrå linje, farget
etter kategorien sin. Orientering, avstand og etiketter styres fra
**Innstillinger › Grafisk ruteplan**.

### Velge et tog

Klikk på et togs linje eller etikett for å velge det. Det valgte toget tegnes bredere og over de andre
togene, som tones ned. Det blir valgt i alle grafer som vises, og i fanen **Tog** også. Klikk på en tom
del av grafen, eller trykk **Esc**, for å fjerne valget.

Dobbeltklikk på et tog for å åpne det i fanen **Tog**, med toget utvidet og rullet fram. Når fanen
**Tog** er åpen ved siden av grafen i **Arbeidsområde**, vises toget der i stedet, og grafen blir
stående.

Velger du en konflikt om et tog i listen **Konflikter**, blir det toget også valgt.

### Endre tider i grafen

Det valgte toget har en liten firkant, et **håndtak**, ved hver av ankomst- og avgangstidene sine i
grafen, også ved første ankomst (når lokføreren begynner tjenesten) og siste avgang (når tjenesten
slutter). Et ankomsthåndtak sitter like før tiden sin og et avgangshåndtak like etter, så et tog som
passerer en stasjon, har to håndtak side om side. Dra et håndtak langs tidsaksen for å endre den tiden i
hele minutter. Mens du drar, tegnes det endrede toget stiplet, og den nye tiden vises ved siden av
håndtaket; ingenting endres før du slipper. Trykk **Esc** mens du drar for å avbryte.

- Dra en **avgang**, så flyttes den avgangen og alle senere tider for toget like mye, også siste avgang.
- Dra en **ankomst**, så flyttes den ankomsten og alle tidligere tider like mye, også første ankomst.
- Dra **første ankomst**, så endres bare når tjenesten begynner.
- Dra **siste avgang**, så endres bare når tjenesten slutter.

En avgang kan ikke dras til før togets ankomst til samme stasjon, og en ankomst ikke til etter avgangen.
En endring som ville ført toget utenfor planens start- og sluttid, blir ikke gjort, med mindre **Utvid
plantider automatisk?** er krysset av under **Innstillinger › Generelt**.

Dra selve linjen til det valgte toget, bort fra håndtakene, for å flytte hele toget. Alle togets tider
flyttes like mange minutter, også tjenestens start og slutt. Mens du drar, tegnes det flyttede toget
stiplet, og den nye første avgangen vises ved pekeren; ingenting endres før du slipper, og **Esc**
avbryter. Et vanlig klikk på linjen velger fortsatt toget, og et dobbeltklikk åpner det fortsatt. En
flytting som ville ført toget utenfor planens start- og sluttid, blir ikke gjort, på samme vilkår som en
endret tid.

**Angre** i verktøylinjen, eller **Ctrl+Z** mens grafen har fokus (klikk i den først), angrer den siste
endringen av tider som er gjort i grafen, en flyttet tid eller et flyttet tog; pek på knappen for å se hva den angrer. De ti siste endringene kan
angres, til siden lastes inn på nytt eller en annen plan åpnes. En endring av et tog som har blitt endret
igjen siden, for eksempel i fanen **Tog**, blir ikke angret, slik at den senere endringen beholdes. En
start- eller sluttid som ble utvidet automatisk, blir stående som den er.

### Togets meny

Høyreklikk på et tog for å åpne menyen til toget; toget blir også valgt. Når et tog er valgt, åpner også
et høyreklikk på en tom del av grafen menyen til toget, og det gjør **Shift+F10** og menytasten også når
grafen har fokus. Piltastene flytter mellom punktene, og **Esc**, **Tab** eller et klikk utenfor menyen
lukker den. Grafen har da fokus igjen, så tastene virker med en gang.

- **Rediger** åpner toget i fanen **Tog**, som et dobbeltklikk.
- **Dupliser…** åpner **Kopier tog** med toget allerede valgt, så du bare angir forskyvningen, retningen
  og eventuelle gjentakelser.
- **Slett** sletter toget når du har bekreftet det. Punktet kan ikke velges mens toget brukes av et
  materiellomløp eller en førertjeneste; pek på det for å se hvorfor.
- Under **Kategori** velger du togets kategori; den nåværende kategorien vises i fet skrift.

Duplisering, sletting og endring av kategori angres ikke med **Angre**.

### Nødvendige lokførere

Når **Forventet antall lokførere** er angitt under **Innstillinger › Generelt**, følger en stripe med søyler
grafenes tidsakse – over dem med vannrett tidsakse, til venstre for dem med loddrett. Hver
søyle viser hvor mange lokførere som trengs på det tidspunktet, på den travleste kjøresesjonen:

- hvert tog og hver skifteoppgave trenger en fører fra sin første ankomst til sin siste avgang,
  medregnet oppholdene underveis,
- en fører i en **tjeneste** er også bundet mellom togene tjenesten kjører – venter eller går til
  neste – og før det første toget eller etter det siste, når tjenestens start- eller sluttidspunkt
  er satt til å strekke seg utenfor dem.

Søylene farges etter antallet du forventer: røde når det trengs flere førere enn
forventet, grønne når akkurat så mange, gule når én eller to er til overs, og grå når tre eller flere
er til overs. En strek markerer det forventede antallet. Pek på en søyle for å se tidene og antallet.

### Start- og sluttidspunkt

Grafen viser tidsrammen som er definert i **Innstillinger › Generelt**.
Et spesielt alternativ får grafen til å vise et helt døgn fra 00:00 til 24:00 ved kontinuerlig drift.
Et tog hvis tider fortsetter etter midnatt, brytes rundt og fortsetter fra 00:00 i begynnelsen av aksen.
