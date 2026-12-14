
# December 14

**Code-alongs:**  
[L007_Logging_and_Tracking](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L007_Logging_and_Tracking)  

## Innehållsförteckning

- [Simple Logging](#simple-logging)
- [Change Tracking](#change-tracking)
  - [DbContext och Unit of Work](#dbcontext-och-unit-of-work)
  - [Entity States](#entity-states)
  - [Snapshot och DetectChanges](#snapshot-och-detectchanges)
  - [Change Tracker DebugView](#change-tracker-debugview)
  - [SaveChanges](#savechanges)
- [Arbeta med relaterade entiteter](#arbeta-med-relaterade-entiteter)
- [CRUD med EF Core](#crud-med-ef-core)
- [Connected och Disconnected Scenarios](#connected-och-disconnected-scenarios)
  - [Connected Scenario](#connected-scenario)
  - [Disconnected Scenario](#disconnected-scenario)
- [Manuell hantering av Change Tracking](#manuell-hantering-av-change-tracking)
  - [Add, Update, Remove och Attach](#add-update-remove-och-attach)
  - [Object Graph](#object-graph)
  - [EntityEntry](#entityentry)
  - [Uppdatera enskilda Properties](#uppdatera-enskilda-properties)
- [AsNoTracking](#asnotracking)
- [Koppling till laborationen](#koppling-till-laborationen)

---

## Simple Logging

Hittills har vi låtit Entity Framework Core generera och exekvera SQL-kod åt oss utan att närmare undersöka vilken kod som faktiskt skickas till databasen.

Genom att aktivera logging kan vi få information om vad EF Core gör bakom kulisserna.

Detta är användbart för att:

- Felsöka våra applikationer.
- Undersöka hur LINQ-frågor översätts till SQL.
- Se när databasanrop faktiskt sker.
- Undersöka vilka förändringar som sparas i databasen.
- Upptäcka onödiga databasanrop och ineffektiva frågor.

Vi konfigurerade logging i vår DbContexts `OnConfiguring()` med metoden `LogTo()`.

Metoden tar emot en delegate som anropas med respektive loggmeddelande. Vi kan exempelvis använda `Console.WriteLine`, men också skriva en egen metod för att formatera meddelandena, skriva dem till en fil eller hantera dem på något annat sätt.

I dagens demonstration skrev vi en egen metod, `MyLogger()`, för att göra utskrifterna mer lättlästa med hjälp av färgkodning.

### Log Levels

Alla loggmeddelanden är inte lika viktiga. Genom att ange en lägsta Log Level kan vi filtrera bort information som vi inte är intresserade av.

De olika nivåerna är, i stigande ordning:

- Trace
- Debug
- Information
- Warning
- Error
- Critical

Om vi exempelvis väljer `LogLevel.Information` får vi även meddelanden från högre nivåer, men inte Debug och Trace.

### Log Categories

Vi kan även filtrera loggmeddelanden utifrån vilken del av EF Core de kommer från.

Det finns bland annat kategorier för:

- Database
- Query
- ChangeTracking
- Model
- Infrastructure
- Migrations

Kategorierna är hierarkiska. Kategorin Database innehåller exempelvis underkategorier för Command, Connection och Transaction.

I dagens demonstration valde vi framför allt kategorin `DbLoggerCategory.Database.Name` tillsammans med `LogLevel.Information` för att kunna följa kommunikationen med databasen utan att få alltför mycket annan information.

Vi tittade även på hur vi med `DbContextLoggerOptions` kan konfigurera vilken metadata som ska inkluderas i loggmeddelandena.

### Sensitive Data Logging

Som standard döljer EF Core känsliga datavärden i sina loggmeddelanden.

Med `EnableSensitiveDataLogging()` kan vi även få se exempelvis de parametervärden som skickas tillsammans med SQL-koden.

Detta är användbart vid utveckling och felsökning, men vi behöver vara försiktiga med att aktivera det i produktionsmiljöer.

Personuppgifter och annan känslig information ska inte oavsiktligt hamna i loggfiler.

## Change Tracking

Change Tracking är en av de centrala funktionerna i Entity Framework Core.

När vi hämtar information från databasen får vi tillbaka vanliga C#-objekt som vi kan arbeta med i vår applikation.

EF Core behöver samtidigt hålla reda på vilka objekt som ska sparas i databasen och vilka förändringar vi har gjort på dem.

Detta hanteras av vår DbContexts **Change Tracker**.

Entiteter kan börja trackas på olika sätt:

- Genom att hämtas från databasen med en vanlig Tracking Query.
- Genom att vi uttryckligen anropar exempelvis `Add()`, `Attach()` eller `Update()`.
- Genom att EF Core upptäcker nya entiteter som är kopplade till redan trackade entiteter via Navigation Properties.

Att skapa en ny instans av en entitetsklass med `new` innebär däremot inte i sig att EF Core börjar tracka den.

### DbContext och Unit of Work

Varje instans av DbContext har sin egen Change Tracker.

En DbContext är avsedd att representera en relativt kortlivad **Unit of Work**, vilket normalt innebär att vi:

1. Skapar en instans av vår DbContext.
2. Hämtar eller kopplar entiteter till kontexten.
3. Gör eventuella förändringar.
4. Anropar `SaveChanges()`.
5. Disposar kontexten.

Vi använder ofta `using` för att säkerställa att kontexten disposas när vi är färdiga med den.

Entiteter slutar trackas när:

- Kontexten disposas.
- Vi tömmer dess Change Tracker med `ChangeTracker.Clear()`.
- Vi uttryckligen sätter en entitets State till `Detached`.

Själva C#-objekten kan fortfarande finnas kvar efter att kontexten har disposats, men vi har inte längre tillgång till kontextens Tracking-information.

### Entity States

Varje entitet har ett tillstånd (Entity State) i förhållande till en viss DbContext.

Detta tillstånd avgör vad EF Core ska göra med entiteten när vi anropar `SaveChanges()`.

| Entity State | Betydelse | Operation vid SaveChanges |
| --- | --- | --- |
| `Detached` | Entiteten trackas inte av kontexten. | Ingen |
| `Unchanged` | Entiteten är trackad men har inga registrerade förändringar. | Ingen |
| `Added` | Entiteten har markerats för att läggas till i databasen. | INSERT |
| `Modified` | Entiteten har markerats som förändrad. | UPDATE |
| `Deleted` | Entiteten har markerats för borttagning. | DELETE |

Entiteter som hämtas från databasen med en vanlig Tracking Query får normalt tillståndet `Unchanged`.

När vi exempelvis anropar `Add()` på en ny entitet får den istället tillståndet `Added`.

Det är viktigt att förstå att dessa tillstånd tillhör kontextens Tracking-information och inte är vanliga Properties på våra entitetsklasser.

### Snapshot och DetectChanges

Som standard använder EF Core Snapshot Change Tracking.

När EF Core börjar tracka en entitet sparar den information om entitetens ursprungliga värden.

Genom att senare jämföra dessa värden med objektets nuvarande värden kan EF Core avgöra vad som har förändrats.

EF Core håller alltså reda på både:

- Original Values
- Current Values

Det är däremot inte en historik över alla förändringar vi har gjort.

Om vi ändrar samma Property fem gånger innan vi sparar, är det fortfarande det ursprungliga värdet och det nuvarande värdet som är intressanta.

Metoden `ChangeTracker.DetectChanges()` används för att upptäcka förändringar och uppdatera Tracking-informationen.

Denna metod anropas normalt automatiskt när den behövs, exempelvis när vi anropar `SaveChanges()`.

Vi behöver därför sällan anropa den själva, men det kan vara användbart när vi vill undersöka Tracking-informationen under felsökning.

### Change Tracker DebugView

Vi tittade på hur vi kan undersöka innehållet i vår Change Tracker, både genom Visual Studios debugger och genom att skriva ut informationen.

Det finns två användbara representationer:

- `ChangeTracker.DebugView.ShortView` – visar vilka entiteter som trackas och deras tillstånd.
- `ChangeTracker.DebugView.LongView` – visar även information om Properties, värden, relationer och förändringar.

Vi såg att DebugView inte i sig behöver ha uppdaterat entiteternas tillstånd efter att vi förändrat ett objekt. Därför anropade vi `DetectChanges()` innan vi undersökte informationen.

I dagens code-along finns även hjälpmetoden `PrintChangeTrackerDebugInfo()`, som anropar DetectChanges och presenterar informationen med färgkodning.

Genom att kombinera denna utskrift med vår SQL-logging kunde vi följa hela processen från förändringar i våra C#-objekt till den SQL-kod som faktiskt exekverades.

### SaveChanges

När vi anropar `SaveChanges()` använder EF Core informationen i vår Change Tracker för att avgöra vilka operationer som behöver utföras mot databasen.

Change Tracking sker inte bara på entitetsnivå utan även på Property-nivå.

Om vi exempelvis hämtar fyra länder och sedan:

- Ändrar namnet på det första landet.
- Ändrar populationen på det andra landet.
- Inte förändrar det tredje landet.
- Ändrar både namn och population på det fjärde landet.

Så kan EF Core generera UPDATE-satser som endast uppdaterar de kolumner som faktiskt har förändrats.

Det tredje landet behöver inte uppdateras alls.

Om vi tilldelar en Property samma värde som den redan har behöver EF Core normalt inte heller generera någon UPDATE.

Efter ett lyckat anrop till `SaveChanges()` gäller normalt att:

- Added-entiteter övergår till Unchanged.
- Modified-entiteter övergår till Unchanged.
- Deleted-entiteter övergår till Detached.
- De sparade värdena blir den nya utgångspunkten för Change Tracking.

Vi kan alltså fortsätta arbeta med samma objekt och göra ytterligare anrop till `SaveChanges()` inom samma kontext.

Vi såg även hur databasgenererade nycklar, exempelvis Identity-värden, hämtas tillbaka från databasen och tilldelas våra C#-objekt när nya entiteter sparas.

## Arbeta med relaterade entiteter

Vi använde en enkel databas med länder och städer för att undersöka hur EF Core hanterar relationer mellan entiteter.

Ett Country-objekt kan innehålla en samling City-objekt, medan ett City-objekt har en referens till ett Country-objekt.

Genom dessa Navigation Properties kan EF Core förstå hur objekten hör ihop.

Vi demonstrerade hur vi kan lägga till en ny stad som tillhör:

- Ett befintligt land i databasen.
- Ett nytt land som ännu inte finns i databasen.

Om landet redan finns kan vi hämta det från databasen, vilket innebär att det börjar trackas som Unchanged.

Vi kan sedan skapa en ny stad, koppla den till landet och anropa `Add()` på staden.

När vi sparar behöver EF Core endast lägga till staden och koppla den till det befintliga landet.

Om landet däremot är ett nytt objekt kan EF Core upptäcka detta genom stadens Navigation Property och även börja tracka landet som Added.

EF Core kan då hantera i vilken ordning entiteterna behöver sparas och vilka Foreign Key-värden som behöver användas.

Vi behöver alltså inte själva först spara landet, läsa av dess genererade Id och därefter spara staden.

## CRUD med EF Core

Vi gjorde ett antal gemensamma kodexempel för att öva på CRUD-operationer med hjälp av Change Tracking.

Bland annat skapade vi metoder för att:

- Lägga till ett land.
- Hämta alla länder och deras städer.
- Lägga till en stad och vid behov även skapa landet.
- Ta bort en stad utifrån dess Id.
- Hämta och uppdatera ett befintligt land.

Vi använde `FirstOrDefault()` för att hämta en enskild entitet och kontrollera om den faktiskt fanns.

Vi använde även `Any()` för att kontrollera om en stad med ett visst namn redan fanns i ett visst land.

Om vi endast är intresserade av huruvida någonting existerar behöver vi inte hämta alla motsvarande objekt från databasen.

Vi såg också hur vi kan använda Navigation Properties i våra LINQ-frågor, exempelvis för att söka efter en stad utifrån namnet på landet den tillhör.

EF Core kan översätta sådana uttryck till motsvarande SQL utan att vi först behöver ladda in de relaterade objekten.

## Connected och Disconnected Scenarios

Vi skiljde mellan två olika scenarier när vi arbetar med EF Core.

Begreppen handlar om huruvida vi använder samma instans av DbContext för att hämta och spara våra entiteter.

De handlar alltså inte om huruvida vi har en kontinuerligt öppen nätverksanslutning till databasen.

### Connected Scenario

I ett Connected Scenario använder vi samma DbContext för att hämta, förändra och spara våra entiteter.

Ett typiskt exempel är:

1. Skapa en DbContext.
2. Hämta ett land från databasen.
3. Ändra landets namn.
4. Anropa `SaveChanges()`.

Eftersom kontexten har kvar sin Tracking-information kan EF Core själv avgöra vilka Properties som har förändrats.

Vi behöver därför normalt inte anropa `Update()` på ett objekt som vi redan hämtat och förändrat inom samma kontext.

Det räcker att ändra objektet och sedan anropa `SaveChanges()`.

Detta var det scenario vi huvudsakligen arbetade med under förmiddagen.

### Disconnected Scenario

I ett Disconnected Scenario använder vi olika instanser av DbContext för att hämta och spara en entitet.

Ett exempel är när vi:

1. Hämtar ett land i en metod.
2. Returnerar Country-objektet från metoden.
3. Disposar kontexten som användes för att hämta landet.
4. Ändrar objektet någon annanstans i applikationen.
5. Skapar en ny kontext för att spara förändringarna.

Den nya kontexten har ingen information om objektets tidigare värden eller vilka förändringar som har gjorts.

Detta innebär att vi själva behöver koppla objektet till den nya kontexten och tala om vad som ska sparas.

Det är ett vanligt scenario i applikationer där vi exempelvis hämtar information till ett användargränssnitt och låter användaren redigera den innan den senare sparas.

Vi tittade även på en artikel som beskriver skillnaden mellan dessa två scenarier med ytterligare kodexempel:

[Entity Framework Core: Connected vs Disconnected](https://dev.to/christianaugustyn/entity-framework-core-connected-vs-disconnected-3dk7)

## Manuell hantering av Change Tracking

### Add, Update, Remove och Attach

Vi tittade närmare på fyra metoder som kan användas för att påverka hur entiteter trackas av en DbContext.

| Metod | Huvudsaklig funktion |
| --- | --- |
| `Add()` | Markerar en entitet som Added. |
| `Update()` | Markerar en befintlig entitet som Modified. |
| `Remove()` | Markerar en befintlig entitet som Deleted. |
| `Attach()` | Börjar tracka en befintlig entitet som Unchanged. |

Dessa metoder påverkar i första hand kontextens Change Tracker. Förändringarna sparas inte i databasen förrän vi anropar `SaveChanges()`.

Det finns vissa variationer i beteendet beroende på entitetens tidigare tillstånd och nyckelvärden.

För entiteter med automatiskt genererade nycklar kan exempelvis `Update()` och `Attach()` identifiera nya entiteter som saknar ett tilldelat nyckelvärde och markera dem som Added istället.

### Object Graph

En viktig egenskap hos dessa metoder är att de även kan följa objektens Navigation Properties och börja tracka relaterade entiteter.

Den struktur av sammanlänkade objekt som vi har i minnet kallas för en **Object Graph**.

Om vi exempelvis har ett Country-objekt som innehåller en lista med City-objekt kan hela denna struktur påverkas när vi anropar någon av metoderna ovan.

Vi demonstrerade detta genom att:

- Hämta ett land tillsammans med dess städer.
- Disposa den ursprungliga kontexten.
- Ändra landets namn.
- Skapa en ny kontext.
- Anropa `Update()` på landet.

Trots att vi endast hade ändrat landets namn markerades både landet och dess städer som Modified.

När vi sedan anropade `SaveChanges()` genererades UPDATE-satser även för städerna.

Detta beror på att den nya kontexten inte vet vilka förändringar vi faktiskt har gjort sedan objekten hämtades från databasen.

Vi behöver därför vara medvetna om vilka relaterade objekt som finns inlästa när vi använder dessa metoder.

### EntityEntry

Med metoden `Entry()` kan vi få tillgång till Tracking-informationen för en specifik entitet.

Vi kan exempelvis använda:

`db.Entry(country).State`

för att läsa eller uttryckligen sätta entitetens Entity State.

Till skillnad från att använda exempelvis `Update()` påverkar en direkt tilldelning av State endast den specifika entitet vi arbetar med, snarare än att traversera hela dess Object Graph.

Vi demonstrerade hur vi först kunde använda `Attach()` för att börja tracka landet och dess städer som Unchanged.

Därefter satte vi endast landets State till `EntityState.Modified`.

På så sätt kunde vi undvika att även uppdatera städerna i databasen.

### Uppdatera enskilda Properties

Vi kan även vara mer specifika och markera enskilda Properties som förändrade.

I den slutliga versionen av vår demonstration använde vi:

`db.Countries.Attach(country);`

och därefter:

`db.Entry(country).Property(c => c.Name).IsModified = true;`

Detta innebär att vi börjar tracka landet och dess relaterade entiteter, men endast markerar landets Name-Property som Modified.

När vi sedan anropar `SaveChanges()` behöver EF Core endast generera en UPDATE-sats som uppdaterar namnet på landet.

Vi demonstrerade därmed tre olika nivåer av uppdateringar:

| Tillvägagångssätt | Vad vi markerar för uppdatering |
| --- | --- |
| `Update()` | Entiteten och dess relevanta Object Graph. |
| `Entry().State = EntityState.Modified` | Den enskilda entiteten. |
| `Entry().Property(...).IsModified = true` | En specifik Property på entiteten. |

Vilket alternativ som är lämpligast beror på vad vi vet om förändringarna som har gjorts och vad vi faktiskt vill spara i databasen.

## AsNoTracking

Som standard börjar EF Core tracka entiteter som vi hämtar från databasen.

Detta innebär en viss overhead eftersom EF Core behöver lagra och hantera Tracking-information för dessa objekt.

Om vi endast ska hämta information och inte behöver använda Change Tracking inom samma kontext kan vi använda `AsNoTracking()` i vår LINQ-fråga.

Det är exempelvis lämpligt när vi:

- Hämtar information som endast ska presenteras för användaren.
- Hämtar en lista som ska returneras från en metod där kontexten direkt därefter disposas.
- Hämtar stora mängder information som vi inte avser att förändra inom samma kontext.

Objekten som returneras är fortfarande vanliga C#-objekt som vi kan arbeta med och förändra.

AsNoTracking betyder alltså inte att objekten blir skrivskyddade eller att de inte kan sparas senare.

Vi behöver däremot själva koppla dem till en kontext om vi senare vill använda Change Tracking för att spara förändringar.

## Koppling till laborationen

Dagens koncept är särskilt relevanta när ni bygger era WPF-applikationer i labb 2.

Ni kommer exempelvis behöva hämta information från databasen, presentera den för användaren och låta användaren göra förändringar som senare ska sparas.

Fundera därför på:

- Hur länge respektive DbContext behöver finnas kvar.
- Om ni arbetar i ett Connected eller Disconnected Scenario.
- När ni behöver Change Tracking och när ni kan använda AsNoTracking.
- Vilka entiteter och Properties som faktiskt behöver uppdateras.
- Vilka relaterade entiteter som finns inlästa.
- När förändringarna ska sparas i databasen.

Det är inte nödvändigt att använda manuell Change Tracking för alla operationer.

Om vi kan hämta en entitet, förändra den och spara den inom samma kontext kan vi låta EF Core hantera Change Tracking automatiskt.

Använd gärna logging under utvecklingen av laborationen för att undersöka vilken SQL-kod era operationer genererar. (Om ni bygger en WPF-app kan ni t.ex använda Debug.WriteLine som logg-target istället för Console.WriteLine)

Det kan hjälpa er att förstå varför en förändring sparas, varför den inte sparas eller varför EF Core uppdaterar mer information än ni hade tänkt er.

## Vidare läsning

- [EF Core – Simple Logging](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging)
- [EF Core – Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [EF Core – Change Tracker Debugging](https://learn.microsoft.com/en-us/ef/core/change-tracking/debug-views)
- [EF Core – Explicitly Tracking Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/explicit-tracking)
- [EF Core – Disconnected Entities](https://learn.microsoft.com/en-us/ef/core/saving/disconnected-entities)
- [EF Core – Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
