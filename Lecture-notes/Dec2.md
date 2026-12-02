
# December 02

**Code-alongs:**  
[019_Script_used_for_backupDemo.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/019_Script_used_for_backupDemo.sql)  
[020_Music_Join_Exercise_Solution.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/020_Music_Join_Exercise_Solution.sql)  

## Backupstrategier

Idag pratade vi om hur vi kan skydda våra databaser mot dataförlust och hur vi kan återställa dem om någonting går fel.

Det finns många olika anledningar till att data kan gå förlorad:

- Hårdvarufel.
- Brand, stöld eller andra fysiska skador.
- Buggar i applikationer.
- Mänskliga misstag, exempelvis en `UPDATE` utan `WHERE`.
- Skadlig kod och ransomware.

Det räcker inte nödvändigtvis att ha en backup på samma dator som originaldatabasen. Om datorn förstörs riskerar vi att förlora både databasen och backupen.

Vi pratade därför bland annat om **Off-site Backup**, där säkerhetskopior förvaras på en annan fysisk plats, och vikten av att även skydda säkerhetskopiorna mot obehörig åtkomst och manipulation.

Det är också viktigt att regelbundet testa att säkerhetskopiorna faktiskt går att återställa.

**Syftet med en backup är inte att skapa en backupfil, utan att kunna återställa data när det behövs.**

## RPO och RTO

När man planerar en backup- och återställningsstrategi behöver man ta hänsyn till verksamhetens behov.

Två centrala begrepp är:

- **RPO (Recovery Point Objective)** – hur mycket data vi maximalt kan acceptera att förlora, uttryckt i tid.
- **RTO (Recovery Time Objective)** – hur lång tid vi maximalt kan acceptera att systemet är otillgängligt innan det har återställts.

Om vi exempelvis endast tar en backup varje natt riskerar vi att förlora upp till ett dygns förändringar.

Olika verksamheter har väldigt olika krav. För ett banksystem kan även en mycket liten dataförlust vara oacceptabel, medan det för andra system kan vara fullt tillräckligt att återställa gårdagens data.

Vi pratade även kort om redundanta system och RAID, som kan användas för att minska risken för driftstopp vid hårdvarufel.

Redundans är däremot inte en ersättning för backup. Om vi exempelvis av misstag tar bort data kan samma förändring även påverka de redundanta kopiorna.

## Repetition – ACID och transaktionsloggen

Inför genomgången av olika backuptyper repeterade vi de fyra ACID-egenskaperna:

- **Atomicity** – allt eller inget.
- **Consistency** – databasens integritetsregler ska bevaras.
- **Isolation** – samtidiga transaktioner ska hanteras på ett korrekt sätt.
- **Durability** – bekräftade förändringar ska överleva en systemkrasch.

En viktig del av implementationen av dessa egenskaper är SQL Servers **Transaction Log** (transaktionslogg).

En SQL Server-databas består normalt av minst två filer:

- `.mdf` – databasens primära datafil.
- `.ldf` – databasens transaktionslogg.

Transaktionsloggen innehåller information om de förändringar som görs i databasen. Med hjälp av denna kan SQL Server bland annat rulla tillbaka transaktioner och återställa databasen till ett konsekvent tillstånd efter en krasch.

Även när vi kör enskilda SQL-kommandon utan att uttryckligen skriva `BEGIN TRANSACTION` och `COMMIT` hanteras dessa normalt som transaktioner.

Transaktionsloggen kan också användas för att återställa förändringar som har gjorts sedan en tidigare backup.

## Olika typer av backup i SQL Server

Vi utgick delvis från artikeln [*Understanding SQL Server Backup Types*](https://www.sqlshack.com/understanding-sql-server-backup-types/) och fokuserade på de vanligaste typerna av backup.

### Full Backup

En Full Backup innehåller hela databasen, inklusive dess data och databasobjekt som tabeller, vyer, Stored Procedures och index.

Den innehåller även den del av transaktionsloggen som behövs för att kunna återställa databasen till ett konsekvent tillstånd.

Everyloop-databasen som vi importerade i början av kursen distribuerades som en sådan backup.

Problemet med att enbart använda Full Backups är att de kan ta mycket tid och lagringsutrymme om databasen är stor.

### Differential Backup

En Differential Backup innehåller de delar av databasen som har förändrats sedan den senaste ordinarie Full Backup.

Om vi exempelvis har en stor databas där endast en liten del av datat förändras varje dag behöver vi inte säkerhetskopiera hela databasen varje gång.

Differential Backups är **kumulativa**. Varje Differential Backup utgår från samma Full Backup, inte från föregående Differential Backup.

Det innebär också att de normalt blir större och större fram tills vi tar en ny ordinarie Full Backup.

Vid en återställning behöver vi endast den aktuella Full Backup och den senaste tillhörande Differential Backup, inte alla mellanliggande Differential Backups.

### Transaction Log Backup

En Transaction Log Backup säkerhetskopierar transaktionsloggens nya loggposter sedan föregående ordinarie Transaction Log Backup.

Till skillnad från Differential Backups är dessa **inkrementella**.

Vid en återställning behöver vi därför ha en obruten kedja av de Transaction Log Backups som krävs för att återskapa förändringarna fram till den önskade tidpunkten.

Eftersom vi har information om förändringarna i databasen kan vi även återställa databasen till en specifik tidpunkt, inte bara till tidpunkten då en backup togs.

Detta kallas **Point-in-Time Restore**.

### Tail-Log Backup

Om någonting går fel mellan två Transaction Log Backups kan det fortfarande finnas förändringar i databasens aktiva transaktionslogg som ännu inte har säkerhetskopierats.

Innan vi påbörjar en återställning kan vi därför, om transaktionsloggen fortfarande är tillgänglig, göra en **Tail-Log Backup**.

På så sätt kan vi även få med förändringar som har gjorts efter den senaste ordinarie backupen.

### Copy-Only Backup

Ibland vill vi göra en extra Full Backup utanför vår ordinarie backupstrategi, exempelvis för att skapa en kopia av en produktionsdatabas till en testmiljö.

En vanlig Full Backup blir en ny bas för kommande Differential Backups.

Genom att göra en **Copy-Only Backup** kan vi skapa en komplett kopia av databasen utan att påverka den befintliga differentialbasen.

## Recovery Models

I SQL Server kan vi konfigurera en Recovery Model för varje enskild databas.

Denna inställning påverkar bland annat hur transaktionsloggen hanteras och vilka möjligheter vi har att återställa databasen.

Det finns tre olika Recovery Models:

- **Simple** – tillåter Full och Differential Backups, men inte Transaction Log Backups.
- **Full** – möjliggör Transaction Log Backups och Point-in-Time Restore.
- **Bulk-Logged** – en variant som bland annat kan minska loggningen vid vissa större bulkoperationer, men som har vissa begränsningar vid Point-in-Time Restore.

Vi fokuserade huvudsakligen på Simple och Full.

Även med Simple Recovery Model används transaktionsloggen för exempelvis rollback och återställning efter en systemkrasch. Skillnaden är att utrymmet för loggposter som inte längre behövs normalt kan återanvändas utan att vi först tar en Transaction Log Backup.

Med Full Recovery Model behöver vi däremot regelbundet säkerhetskopiera transaktionsloggen för att möjliggöra återanvändning av loggutrymmet.

Att välja Full Recovery Model utan att konfigurera Transaction Log Backups kan därför leda till att loggfilen fortsätter växa.

## Exempel på en backupstrategi

En möjlig strategi skulle kunna vara:

- Full Backup en gång i veckan.
- Differential Backup varje natt.
- Transaction Log Backup varje timme.

Vid en återställning använder vi då:

1. Senaste lämpliga Full Backup.
2. Senaste tillhörande Differential Backup före den önskade återställningstidpunkten.
3. De Transaction Log Backups som behövs för att komma fram till den önskade tidpunkten.
4. Eventuellt en Tail-Log Backup.

Det finns ingen enskild backupstrategi som passar alla databaser. Hur ofta vi tar respektive typ av backup beror bland annat på databasens storlek, hur ofta datat förändras och verksamhetens krav på RPO och RTO.

## Backup – praktisk demonstration

Vi skapade en ny databas, `BackupDemo`, med Full Recovery Model och en tabell innehållande genererade GUID-värden och tidsstämplar.

Vi använde bland annat `GENERATE_SERIES()` och `NEWID()` för att snabbt generera stora mängder testdata.

Därefter skapade vi följande backuper:

| Backup | Nya rader | Totalt antal rader |
| --- | ---: | ---: |
| Full Backup | 1 000 000 | 1 000 000 |
| Differential Backup 1 | 100 000 | 1 100 000 |
| Differential Backup 2 | 100 000 | 1 200 000 |
| Transaction Log Backup 1 | 10 000 | 1 210 000 |
| Transaction Log Backup 2 | 10 000 | 1 220 000 |

Vi jämförde storleken på de olika backupfilerna för att se hur de förhöll sig till varandra.

Vi kunde bland annat se att den andra Differential Backup blev större än den första, eftersom den innehöll förändringar sedan samma Full Backup.

Den första Transaction Log Backup blev också betydligt större än den efterföljande, eftersom den behövde få med tidigare loggposter som ännu inte hade säkerhetskopierats.

I SSMS kan vi skapa backuper genom att högerklicka på databasen och välja **Tasks → Back Up**.

Precis som med många andra dialogrutor i SSMS kan vi även generera motsvarande SQL-kod med hjälp av Script-funktionen.

## Restore och Point-in-Time Restore

Efter att vi hade skapat våra backuper lade vi till ytterligare 5 000 rader i databasen.

Därefter simulerade vi ett mänskligt misstag genom att köra en `UPDATE` utan `WHERE`, vilket skrev över datat i samtliga rader.

Målet var nu att återställa databasen så att:

- Alla 1 225 000 rader fortfarande fanns kvar.
- Den felaktiga uppdateringen inte kom med.

Vi använde **Restore Database** i SSMS och valde en specifik tidpunkt i dess Timeline, precis efter att vi hade lagt till de sista raderna, men innan den felaktiga uppdateringen.

Eftersom vi tog en Tail-Log Backup kunde vi även få med förändringarna som hade gjorts efter den senaste Transaction Log Backup.

Vi valde att återställa databasen till en ny databas, `RestoreDemo`, så att vi kunde jämföra resultatet med originaldatabasen.

Detta demonstrerade en av de stora fördelarna med Transaction Log Backups: vi kan återställa databasen till en tidpunkt precis innan någonting gick fel.

Vi pratade även kort om databasens **Restoring State**. När vi återställer flera backupfiler efter varandra behöver databasen vara kvar i detta tillstånd tills vi har läst in alla nödvändiga backuper.

I SQL-kod hanteras detta med `NORECOVERY` och `RECOVERY`.

## SQL Server Agent

I praktiken vill vi naturligtvis inte behöva ta alla dessa backuper manuellt.

**SQL Server Agent** är en separat tjänst som kan användas för att automatisera och schemalägga olika uppgifter på SQL Server.

Vi kan skapa ett **Job** som bland annat innehåller:

- **Steps** – vilka operationer som ska utföras, exempelvis T-SQL-script eller PowerShell-kommandon.
- **Schedules** – när operationerna ska utföras.

Uppgifter kan köras vid en specifik tidpunkt eller återkommande enligt ett schema.

Vi demonstrerade detta genom att skapa ett Job som automatiskt lade till en ny rad i vår demodatabas var tionde sekund.

Andra användningsområden är exempelvis:

- Automatiska backuper.
- Regelbunden import och export av data.
- Databasunderhåll.
- Bearbetning av data och generering av rapporter.

Vi nämnde även skillnaden mellan att stoppa en pågående körning av ett Job och att inaktivera det så att det inte fortsätter köras enligt sitt schema.

## Ola Hallengren – SQL Server Maintenance Solution

Vi nämnde även Ola Hallengren, en svensk databasadministratör som har utvecklat en samling fritt tillgängliga SQL-script för underhåll av SQL Server.

Dessa används i stor utsträckning i branschen och innehåller bland annat lösningar för:

- Backup.
- Integritetskontroller.
- Indexunderhåll.

Man behöver alltså inte nödvändigtvis skriva alla sina egna script för att automatisera databasunderhåll.

Webbplats: https://ola.hallengren.com/

## SQL Server Object Explorer i Visual Studio

Det finns även en SQL Server-klient integrerad direkt i Visual Studio.

Genom **View → SQL Server Object Explorer** kan vi ansluta till SQL Server utan att behöva öppna SSMS.

Om verktyget saknas kan vi installera SQL Server Data Tools (SSDT) via Visual Studio Installer.

Vi tittade även kort på **LocalDB**, en lättviktsvariant av SQL Server Express som framför allt är avsedd för lokal utveckling.

SQL Server Object Explorer kan bland annat användas för att:

- Utforska databaser och databasobjekt.
- Skapa och ändra tabeller.
- Visa och redigera data.
- Köra SQL-frågor.

Vi tittade särskilt på Table Designer, där vi kan arbeta med både den grafiska representationen av en tabell och motsvarande SQL-kod samtidigt.

Visual Studios databasverktyg fungerar bra för många av de uppgifter vi utför som utvecklare, medan SSMS har mer omfattande verktyg för databasadministration.

## Genomgång av JOIN-övningen – Music

Vi gick igenom JOIN-övningen där vi skulle hämta information om samtliga låtar i en specifik spellista i Everyloop-databasen.

För att få fram all information behövde vi kombinera data från sex olika tabeller:

- `Tracks`
- `Genres`
- `Albums`
- `Artists`
- `Playlist_Track`
- `Playlists`

Vi använde databasdiagrammet för att förstå hur tabellerna hör ihop och vilka kolumner vi behöver använda i våra JOIN-villkor.

Vi såg bland annat att vi inte kunde gå direkt från en låt till dess artist, utan behövde gå via albumet.

Vi repeterade även hur en kopplingstabell används för att representera en many-to-many-relation. En låt kan förekomma i flera spellistor och en spellista kan innehålla flera låtar.

En bra strategi när man skriver mer komplexa SQL-frågor är att börja med den mest centrala tabellen och sedan bygga vidare med en JOIN i taget.

På så sätt kan man kontinuerligt kontrollera att resultatet blir som man förväntar sig.

## Beräkningar och formatering

I samband med JOIN-övningen tittade vi även på hur vi kan transformera och presentera datat.

Vi repeterade och använde bland annat:

- Heltalsdivision och modulo (`%`).
- `CAST()` för konvertering mellan datatyper.
- `FORMAT()` för att formatera värden.
- `CONCAT()` och `RIGHT()` för att bygga upp strängar.
- `ISNULL()` för att ersätta NULL med ett annat värde.
- `POWER()` för beräkning av potenser.

Vi omvandlade filstorlekar från bytes till större enheter och låtarnas längd från millisekunder till minuter och sekunder.

Vi tittade på flera alternativa lösningar för att formatera låtarnas längd, bland annat genom att använda `DATEADD()` tillsammans med `FORMAT()`.

`DATEADD()` kan även användas mer generellt för att beräkna datum och tidpunkter ett visst antal dagar, månader, timmar eller andra tidsenheter framåt eller bakåt i tiden.

## Lagring kontra presentation av data

Avslutningsvis pratade vi om skillnaden mellan hur data lagras och hur den presenteras.

Vi jämförde bland annat följande datatyper:

- `date` – endast datum.
- `time` – endast tid.
- `datetime` – datum och tid.
- `datetime2` – datum och tid med större datumintervall och möjlighet till högre precision än `datetime`.

För nya databaser är `datetime2` normalt att föredra framför `datetime` när vi behöver lagra både datum och tid.

Behöver vi endast lagra ett datum, exempelvis ett födelsedatum, är `date` ett lämpligare val.

Vi pratade också om att inte i onödan förlora information genom att avrunda eller formatera data för tidigt.

Om vi exempelvis avrundar ett numeriskt värde i en View kan den som senare använder vyn inte längre komma åt värdets ursprungliga precision genom den vyn.

Ofta är det därför bättre att behålla datat i dess ursprungliga form och istället formatera det när det ska presenteras för slutanvändaren, exempelvis i vår C#-applikation.
