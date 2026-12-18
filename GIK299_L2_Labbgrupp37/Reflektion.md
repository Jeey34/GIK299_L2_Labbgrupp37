# Reflektion – Labb 2 Labbgrupp 37

I den här labben har vi delat upp koden i två filer. I Program.cs ligger menyn och användarens inmatningar. I TemperaturAnalys.cs ligger arrayen med temperaturerna för maj och alla uträkningar. Det gjorde det lättare att hitta och förstå koden.

Vi fick inte använda LINQ, så vi använde vanliga loopar och if-satser. För att sortera temperaturerna använde vi bubble sort på en kopia av arrayen. På så sätt ändrade vi inte ordningen på dagarna i originalarrayen.

Vi använde Git och GitHub för att samarbeta och skapade varsin branch (junus och osman). Det var lite svårt i början att förstå hur branches och terminalen fungerade. Vi hade också problem med att projektet använde .NET 11 när vi hade .NET 10 installerat. Det löste vi genom att ändra till net10.0 i projektfilen.

Det svåraste med koden var att hålla koll på indexen i arrayen. Dag 1 har index 0 och dag 31 har index 30. Det var extra viktigt när vi skulle visa dagen före och dagen efter utan att programmet kraschade. Att hitta den vanligaste temperaturen tog också lite tid att lösa med dubbla loopar.

En nackdel med arrayer är att de har en fast storlek. Om Disa vill analysera flera månader eller lägga till fler dagar behöver vi skapa en större array och kopiera över temperaturerna. En lista hade kunnat vara ett bättre alternativ eftersom den kan växa när man lägger till nya värden.

Under labben har vi lärt oss mer om arrayer, loopar, if-satser och sortering. Vi har också fått en bättre förståelse för hur Git och GitHub fungerar när man jobbar tillsammans.
