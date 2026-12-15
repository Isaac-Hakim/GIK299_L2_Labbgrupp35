# Reflektion

Vi valde en array eftersom maj har 31 dagar och vi behöver spara
en temperatur för varje dag. Med en for-loop kan vi gå igenom
alla temperaturer och göra beräkningar.

En nackdel är att en array har en bestämd storlek. Om vi vill
spara fler dagar behöver vi en större array. Vi behöver också
tänka på att första dagen finns på plats 0 i arrayen.

När vi sorterar temperaturerna använder vi en kopia. Då finns
dagarna kvar i rätt ordning i originalet. Vi håller också reda
på vilken dag varje temperatur hör till.

Vi har menyn i Program.cs och beräkningarna i TemperaturAnalys.cs.
Det gör det lättare att hitta i koden och dela upp arbetet.

Vi fick problem när vi skulle slå ihop vår kod med Git.
Vi behövde gå igenom ändringarna och välja vad som skulle vara
kvar. Nästa gång behöver vi vara tydligare med vem som skriver
vilken del och hämta varandras ändringar oftare. Vi hade någon merge
konflit här och där. Men vi löste det tillslut. 
