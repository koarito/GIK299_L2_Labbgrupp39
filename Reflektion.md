## Reflektion – Arrayens fasta storlek

Implementationen använder en array med 31 element för att lagra temperaturdata för varje dag i maj. Eftersom antalet
dagar är känt på förhand är en array en lämplig datastruktur. Elementets index används för att härleda vilken dag i maj
temperaturen avser.

Om Disa i framtiden skulle vilja analysera flera månader eller lägga till dagar i efterhand skulle arrayens fasta
storlek bli en begränsning. En ny, större array skulle behöva skapas och den befintliga temperaturdatan kopieras över.

En alternativ lösning hade varit att använda en `List<int>`, eftersom en lista har en dynamisk storlek. Detta skulle
dock endast lösa problemet med arrayens fasta storlek. Kopplingen mellan datum och temperatur skulle fortfarande vara
beroende av elementets index och ett känt startdatum, vilket förutsätter att temperaturdatan lagras kronologiskt utan
luckor (inte realistiskt).

En mer passande lösning hade därför varit att använda `Dictionary<DateOnly, int>`, där nyckeln är datumet och
värdet är temperaturen. På så sätt skulle kopplingen mellan datum och temperatur vara oberoende av elementens ordning.
Det skulle även möjliggöra att lägga till data för tidigare datum, hantera saknade dagar och analysera flera månader
eller år på ett mer hållbart sätt.

För denna uppgift är en array en lämplig datastruktur då omfattningen är begränsad till maj och antalet dagar är
känt på förhand.