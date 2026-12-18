# Reflektion – Labb 2 (Labbgrupp 37)

I den här labben har vi delat upp koden i två filer. I `Program.cs` ligger
menyn och allt där användaren får skriva in saker, och i `TemperaturAnalys.cs`
ligger arrayen med temperaturerna för maj och alla uträkningar. Det gjorde det
lättare att hitta i koden.

Vi fick inte använda LINQ eller färdiga sorteringsmetoder, så vi har gjort allt
med vanliga loopar och `if`-satser. För att sortera temperaturerna använde vi
bubble sort på en kopia av arrayen, så att vi inte råkade ändra ordningen på
dagarna i originalarrayen.

Vi jobbade i Git och GitHub och skapade varsin branch (`junus` och `osman`) så
vi inte skulle råka ändra i varandras kod. Det har varit utmanande att jobba
med GitHub, speciellt med att få ordning på branches, terminalen och att få in
allt på rätt ställe. Vi fick också lite strul i början med att projektet låg på
.NET 11 när vi bara hade .NET 10 installerat, vilket gav en massa fel. Det löste
sig när vi ändrade till `net10.0` i `.csproj`-filen.

Det svåraste i själva koden var att hålla koll på indexen i arrayen, alltså
att dag 1 är index 0 och dag 31 är index 30, speciellt när man skulle visa dagen
före och dagen efter utan att programmet kraschade. Att hitta den vanligaste
temperaturen tog också lite tid att få ihop med dubbla loopar. Annars flöt det
på bra och vi har lärt oss mycket mer om arrayer, loopar och hur Git funkar.
