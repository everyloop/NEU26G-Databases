
# December 22

**Code-along:**  
[L008_SQLite](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L008_SQLite)  

## SQLite

SQLite är en av världens mest använda databasmotorer, men skiljer sig från SQL Server och många andra relationsdatabassystem genom sin arkitektur.

SQLite är en **Embedded Database Engine**, vilket innebär att databasmotorn integreras som ett bibliotek i vår applikation istället för att köras som en separat serverprocess.

Applikationen läser och skriver direkt till en lokal databasfil, som innehåller bland annat tabeller, index och vyer.

SQLite är fritt att använda (Public Domain), har låga systemkrav och kräver i princip ingen installation, konfiguration eller administration av någon separat databasserver.

Trots sin enkelhet har SQLite stöd för många av de koncept vi tidigare arbetat med, inklusive relationer, integritetsvillkor, transaktioner och ACID.

## SQLite kontra SQL Server

SQLite är inte i första hand tänkt som en ersättare till SQL Server, utan är utvecklat för att lösa andra typer av problem.

| SQL Server | SQLite |
| --- | --- |
| Client-server architecture | Embedded database |
| Separat serverprocess | Bibliotek i applikationen |
| Anslutning till en server | Direkt åtkomst till en databasfil |
| Centraliserad datalagring | Framför allt lokal datalagring |
| Hanterar många samtidiga skrivande klienter | En skrivande transaktion åt gången |
| Kräver installation och administration | Minimalt behov av konfiguration |

Ett bra sätt att tänka på SQLite är därför som ett alternativ till att själv spara och läsa information från filer i sin applikation.

I en av våra tidigare C#-laborationer sparade vi exempelvis information i en JSON-fil för att behålla informationen mellan programstarter.

Med SQLite hade vi istället kunnat spara informationen i en lokal relationsdatabas och samtidigt fått tillgång till SQL, filtrering, relationer, index och transaktioner.

## Användningsområden

SQLite används bland annat i:

- Mobilapplikationer.
- Webbläsare och desktopapplikationer.
- Embedded Systems (inbyggda system).
- Internet of Things (IoT).
- Lokal lagring av inställningar och sparfiler i spel.
- Databaser för mindre webbapplikationer.
- Överföring av data mellan olika system.

SQLite passar särskilt bra när vi vill ha en självständig applikation som kan lagra och bearbeta information lokalt, utan att vara beroende av en separat databasserver eller nätverksanslutning.

Ett traditionellt Client-server Database System är däremot ofta lämpligare när många klienter behöver komma åt en gemensam databas över nätverket, när vi har många samtidiga skrivoperationer eller när vi behöver mer avancerad centraliserad administration.

## SQL-dialekter

SQL är ett standardiserat språk, men olika databassystem har sina egna implementationer och utökningar av språket.

De grundläggande CRUD-operationerna som vi lärt oss fungerar till stor del likadant i SQLite som i SQL Server.

Det finns däremot skillnader i exempelvis:

- Inbyggda funktioner.
- Datatyper.
- Databasobjekt.
- Syntax för vissa operationer.

Ett exempel är att vi i T-SQL använder `TOP` för att begränsa antalet rader i ett resultat, medan vi i SQLite använder `LIMIT`.

SQLite har inte heller stöd för Stored Procedures på samma sätt som SQL Server.

De grundläggande kunskaperna vi har fått under kursen är alltså användbara även i andra relationsdatabassystem, men vi kan behöva anpassa syntaxen och läsa dokumentationen för respektive system.

## Datatyper i SQLite

SQLite har en betydligt enklare och mer flexibel hantering av datatyper än SQL Server.

SQLite använder fem så kallade Storage Classes:

| Storage Class | Beskrivning |
| --- | --- |
| `NULL` | Avsaknad av ett värde. |
| `INTEGER` | Heltal. |
| `REAL` | Flyttal. |
| `TEXT` | Text. |
| `BLOB` | Binärdata. |

SQLite har ingen separat datatyp för Boolean, utan representerar normalt dessa värden som heltalen 0 och 1.

Det finns inte heller någon separat datatyp för datum och tid. Dessa kan istället representeras på olika sätt:

- TEXT – exempelvis en sträng i ISO 8601-format.
- INTEGER – exempelvis Unix Time, antalet sekunder sedan 1 januari 1970 (UTC).
- REAL – ett värde som representerar ett Julian Day Number.

SQLite har generellt en mer flexibel typning än SQL Server. Att ange en datatyp på en kolumn innebär därför inte alltid samma begränsningar som vi är vana vid från SQL Server.

Exempelvis innebär `VARCHAR(50)` inte automatiskt att en text begränsas till 50 tecken i SQLite. En sådan begränsning kan istället implementeras med ett CHECK Constraint.

## SQLite med Entity Framework Core

Vi skapade en ny C#-applikation där vi använde EF Core tillsammans med SQLite istället för SQL Server.

Detta illustrerar en av fördelarna med att använda ett ORM-verktyg som EF Core.

EF Core tillhandahåller den gemensamma funktionaliteten för bland annat:

- Entity Classes och DbContext.
- Modellering av relationer.
- LINQ-frågor.
- Change Tracking.
- CRUD-operationer.

En **Database Provider** ansvarar sedan för den databasspecifika funktionaliteten, exempelvis att översätta våra LINQ-frågor till SQL som fungerar i det aktuella databassystemet.

Istället för SQL Server-providern installerade vi därför NuGet-paketet:

`Microsoft.EntityFrameworkCore.Sqlite`

Detta paket inkluderar även de beroenden vi behöver för att använda SQLite.

I vår DbContext använde vi sedan `UseSqlite()` istället för `UseSqlServer()`.

I övrigt kunde vi arbeta med EF Core på i stort sett samma sätt som tidigare.

Det betyder dock inte att alla databassystem har exakt samma funktionalitet eller att alla LINQ-uttryck kan översättas på samma sätt av alla providers.

## Connection String

Eftersom SQLite arbetar direkt mot en databasfil behöver vi inte ange något servernamn, IP-adress eller någon Login i vår Connection String.

Istället anger vi bland annat vilken fil vi vill använda.

I demonstrationen använde vi `SqliteConnectionStringBuilder` för att bygga följande Connection String:

`Data Source=demo.db;Mode=ReadWriteCreate`

Data Source anger sökvägen till databasfilen.

Vi tittade även på några olika sätt att öppna en SQLite-databas:

- `ReadOnly` – tillåter endast läsning.
- `ReadWrite` – tillåter läsning och skrivning i en befintlig databas.
- `ReadWriteCreate` – skapar även databasfilen om den inte redan finns.
- `Memory` – lagrar databasen i arbetsminnet istället för i en fil.

En In-memory Database kan exempelvis vara användbar vid automatiserade tester, där vi snabbt vill kunna skapa och återställa en tillfällig databas.

## DB Browser for SQLite

För att inspektera vår databas använde vi programmet **DB Browser for SQLite**.

Till skillnad från SSMS, där vi ansluter till en databasserver, öppnar vi här själva databasfilen.

Programmet ger oss bland annat möjlighet att:

- Inspektera databasens struktur.
- Visa och redigera tabelldata.
- Skriva och exekvera SQL-frågor.
- Inspektera SQL-koden som definierar tabeller och andra databasobjekt.

När vi gör ändringar i DB Browser behöver vi även tänka på att använda **Write Changes** för att spara ändringarna, eller **Revert Changes** för att ångra dem.

Under demonstrationen fick vi även ett exempel på att en öppen databasfil kan orsaka problem när en annan process försöker ta bort eller återskapa filen.

## Automatiskt genererade Id-värden

När vi inspekterade tabellerna som EF Core skapat kunde vi se att SQLite använder `AUTOINCREMENT` istället för SQL Servers `IDENTITY`.

Vi tittade även på den interna tabellen `sqlite_sequence`, som SQLite använder för att hålla reda på de högsta genererade Id-värdena i tabeller som använder AUTOINCREMENT.

I SQLite kan en kolumn som definierats som `INTEGER PRIMARY KEY` automatiskt tilldelas ett Id även utan AUTOINCREMENT. AUTOINCREMENT ger ytterligare garantier kring att tidigare använda Id-värden inte återanvänds automatiskt.

## Praktisk demonstration – Countries och Cities

Vi återanvände vårt tidigare exempel med en One-to-many-relation mellan Country och City.

Genom EF Cores konventioner skapades automatiskt:

- Tabeller för Countries och Cities.
- Primary Keys.
- En Foreign Key mellan Cities och Countries.
- Ett index på Foreign Key-kolumnen.

Vi aktiverade även loggning för att kunna jämföra den SQL-kod som SQLite-providern genererar med den kod vi tidigare sett från SQL Server-providern.

### Undvika duplicerad data

I vår första implementation av metoden AddCity skapade vi både en ny City och en ny Country varje gång metoden anropades.

Detta resulterade i att Sverige lagrades flera gånger i Countries-tabellen.

För att lösa detta ändrade vi metoden så att den först kontrollerade om landet redan fanns i databasen.

Vi använde `FirstOrDefault()` tillsammans med Null-coalescing Operator (`??`) för att antingen återanvända en befintlig Country eller skapa en ny.

Vi använde även `Any()` för att kontrollera om staden redan fanns i det aktuella landet.

Detta blev samtidigt en repetition av hur EF Core hanterar relaterade entiteter och deras olika tillstånd i Change Tracker.

När vi anropar `SaveChanges()` kan EF Core hantera både nya och befintliga entiteter och utföra de operationer som behövs i rätt ordning.

Kom ihåg att Change Tracker inte automatiskt identifierar duplicerad information baserat på exempelvis ett lands namn. Två olika entiteter med samma namn kan fortfarande representera två olika rader i databasen.

Vill vi garantera att dubbletter inte kan uppstå behöver vi även definiera lämpliga integritetsvillkor i databasen.

## Validering i applikationen och databasen

Vi fick även en mer generell diskussion om var vi bör validera information i en applikation.

Om databasen exempelvis har ett integritetsvillkor som säger att ett namn får innehålla maximalt 20 tecken, bör vi då låta databasen neka felaktiga värden eller kontrollera detta redan i applikationen?

De olika nivåerna har delvis olika syften:

- **Frontend** – ger användaren snabb och tydlig återkoppling vid felaktig inmatning.
- **Backend** – validerar inkommande information och säkerställer att applikationens regler följs.
- **Databas** – skyddar dataintegriteten oavsett vilken applikation som försöker modifiera informationen.

Det kan alltså finnas goda anledningar till att samma regel kontrolleras på flera nivåer.

Genom att validera information tidigt kan vi undvika onödiga databasoperationer och ge användaren bättre felmeddelanden.

Databasens integritetsvillkor fungerar samtidigt som ett sista skydd om någon av applikationerna missar att göra motsvarande kontroll.

## Sammanfattning

Under kursen har vi framför allt arbetat med SQL Server, men många av de koncept vi lärt oss är gemensamma för andra relationsdatabassystem.

Dagens lektion visade dels hur en relationsdatabas kan användas utan en separat databasserver, dels hur EF Core gör det möjligt att arbeta med olika databassystem genom ett gemensamt programmeringsgränssnitt.

Valet av databassystem handlar inte nödvändigtvis om vilket system som har flest funktioner, utan om vilket som är bäst lämpat för det problem vi försöker lösa.

För en lokal C#-applikation som behöver spara strukturerad information mellan programstarter kan SQLite vara ett mycket bra alternativ till exempelvis JSON-filer, utan att vi behöver installera och administrera en separat databasserver.
