# Reflektioner
Vi ville göra ett funktionellt program som gör det möjligt för Disa att lägga till fler månader med tillhörande temperaturer. Då kan Disa med hjälp av en som kan skriva lite kod, skapa ett nytt objekt (en månad) och en tillhörande array med dess temperaturvärden.  
Problemet med att ha en array är att det inte går att i efterhand lägga till nya element i den, arrayen är i en fast storlek. Så om Disa hade velat lägga till fler värden i arrayen hade det inte varit möjligt. För att kunna lägga till eller ta bort värden i efterhand behöver man använda sig av en lista, då den är dynamisk.

User story 9 gjorde vi som en vanlig metod först, som bara skulle returnera ett värde, men person 1 ville även returnera de dagarna då den vanligaste temperaturerna förekom. Person 2 hade då sett en youtube video några dagar innan där en touple förekom. Då bollade vi med AI och fick då tips på hur man kunde göra om metoden till en tuple, så vi kunde returnera både temperatur och dag.   
Vår originella lösning till User story 9 funkade bara på 1 temperatur av potentiellt många som förekom lika många gånger så vi tog först högsta förekomsten och sedan alla temperaturer som förekommer lika många gånger som högst förekommande temperatur som också sparas i en lista.

När vi behövde sortera en array valde vi att klona ursprungsarrayen till en ny array. Anledningen var att vi ville behålla den ursprungliga ordningen på värdena, eftersom sorteringen hade ändrat ursprungsarrayen hade detta medfört problem när andra metoder behöver använda arrayen. Exempelvis User story 1 då Disa vill ha en lista med alla temperaturer, listan hade då varit sorterad från lägst temperatur till den högsta, inte den första dagen i månaden till den sista.

I User story 5, få fram mediantemperaturen, valde vi att göra en metod som fungerar på månader med antal jämna dagar samt ojämna dagar. Vi behövde då först använda modulusoperatorn för att få reda på om månaden hade ojämnt eller jämnt antal dagar. Vid ojämnt antal dagar gick det enkelt att räkna ut mediantemperaturen med hjälp av att sortera listan i stigande ordning sen dela på två.  
För att få fram medianen vid jämna dagar behövde vi få fram det undre median-indexet samt det övre median-indexet, och sen addera de två värdena och dela dessa på två.

