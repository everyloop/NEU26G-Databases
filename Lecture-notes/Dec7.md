
# December 07

**Code-alongs:**  
[L003_EFcore_Intro](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L003_EFcore_Intro)  
[L004_ScaffoldedMusic](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L004_ScaffoldedMusic)  

## Innehållsförteckning

- [Entity Framework Core](#entity-framework-core)
- [Object-Relational Mapping (ORM)](#object-relational-mapping-orm)
- [Database Providers](#database-providers)
- [Semantic Versioning](#semantic-versioning)
- [EF Core-modellen](#ef-core-modellen)
  - [Entity Classes](#entity-classes)
  - [DbContext](#dbcontext)
  - [DbSet](#dbset)
- [Conventions](#conventions)
- [Relationer och Navigation Properties](#relationer-och-navigation-properties)
- [EnsureCreated och EnsureDeleted](#ensurecreated-och-ensuredeleted)
- [DbContext Lifetime och Unit of Work](#dbcontext-lifetime-och-unit-of-work)
- [Querying Data – LINQ](#querying-data--linq)
- [IQueryable och IEnumerable](#iqueryable-och-ienumerable)
- [Deferred Execution](#deferred-execution)
- [Inspektera den genererade SQL-koden](#inspektera-den-genererade-sql-koden)
- [Insert Data – Add och SaveChanges](#insert-data--add-och-savechanges)
- [Change Tracking](#change-tracking)
- [Synkrona och asynkrona metoder](#synkrona-och-asynkrona-metoder)
- [Code First och Database First](#code-first-och-database-first)
  - [Code First](#code-first)
  - [Database First](#database-first)
- [EF Core Tools](#ef-core-tools)
- [Migrations](#migrations)
  - [Add-Migration](#add-migration)
  - [Update-Database](#update-database)
  - [Remove-Migration](#remove-migration)
- [Migrations och förändringar av befintlig data](#migrations-och-förändringar-av-befintlig-data)
- [Migrations och versionshantering](#migrations-och-versionshantering)
- [Scaffolding – Reverse Engineering](#scaffolding--reverse-engineering)
- [Dokumentation](#dokumentation)


## Entity Framework Core

**Entity Framework Core (EF Core)** är ett open source-bibliotek för .NET som förenklar utvecklingen av applikationer som arbetar mot databaser.

EF Core är den moderna, plattformsoberoende versionen av Entity Framework, som ursprungligen utvecklades för .NET Framework.

EF Core är ett så kallat **ORM-verktyg (Object-Relational Mapper)**.

ORM är ett generellt begrepp inom programmering och det finns flera olika implementationer för olika programmeringsspråk. Ett annat vanligt alternativ inom .NET är exempelvis Dapper.

## Object-Relational Mapping (ORM)

Grundidén med ORM är att skapa en mapping mellan den objektorienterade representationen av data i vår applikation och den relationella representationen av data i databasen.

I en typisk modell motsvarar:

- En klass i C# en tabell i databasen.
- En Property en kolumn.
- En instans av en klass en rad i tabellen.
- Referenser mellan objekt relationer mellan tabeller.

När vi har satt upp denna mapping kan vi arbeta med vanliga C#-objekt och använda LINQ för att ställa frågor mot databasen.

EF Core ansvarar i bakgrunden för att generera SQL-kod, kommunicera med databasen och omvandla resultatet till C#-objekt.

Det innebär att vi inte längre behöver skriva all den kod som vi tidigare skrev med `SqlConnection`, `SqlCommand` och `SqlDataReader`.

Det betyder däremot inte att våra kunskaper om SQL och databaser har blivit överflödiga. För att kunna utveckla effektiva datadrivna applikationer behöver vi fortfarande förstå bland annat relationer, nycklar, constraints, datatyper, normalisering och hur SQL-frågor fungerar.

## Database Providers

EF Core är inte begränsat till SQL Server, utan kan användas tillsammans med flera olika databashanterare.

Genom olika **Database Providers** kan EF Core anpassa kommunikationen och den genererade SQL-koden till exempelvis:

- SQL Server
- PostgreSQL
- MySQL
- Oracle
- SQLite

Vi installerade följande NuGet-paket för att arbeta mot SQL Server:

`Microsoft.EntityFrameworkCore.SqlServer`

Detta paket har i sin tur beroenden till bland annat `Microsoft.EntityFrameworkCore.Relational` och `Microsoft.EntityFrameworkCore`, vilka därför installeras automatiskt.

Tänk på att välja en version av paketet som är kompatibel med den version av .NET som projektet använder.

## Semantic Versioning

I samband med installationen av NuGet-paketen pratade vi kort om **Semantic Versioning (SemVer)**.

Versionsnummer delas enligt denna standard upp i tre delar:

**MAJOR.MINOR.PATCH**

- **Major** – förändringar som inte är bakåtkompatibla.
- **Minor** – ny funktionalitet som är bakåtkompatibel.
- **Patch** – bakåtkompatibla buggfixar.

Detta är en vanligt förekommande standard för versionshantering av bibliotek och NuGet-paket.

## EF Core-modellen

För att EF Core ska kunna arbeta mot en databas behöver vi en modell som beskriver hur våra C#-klasser ska mappas mot databasen.

Vi utgick från exemplet i Microsofts officiella dokumentation och byggde en enkel modell för bloggar och blogginlägg.

Modellen bestod av två entitetsklasser, `Blog` och `Post`, samt en kontextklass, `BloggingContext`.

### Entity Classes

En entitetsklass är en klass vars instanser representerar entiteter i vår databas.

Våra entitetsklasser är i grunden vanliga C#-klasser med Properties. De behöver inte ärva från någon särskild basklass för att kunna användas av EF Core.

Alla klasser i vår applikation behöver naturligtvis inte vara entitetsklasser. Vi behöver därför tala om för EF Core vilka klasser som ska ingå i modellen.

### DbContext

Vår kontextklass ärver från `DbContext` och fungerar som den huvudsakliga ingången till EF Core.

Den ansvarar bland annat för:

- Konfiguration av databasanslutningen.
- Konfiguration av modellen och dess mapping.
- Att ställa frågor mot databasen.
- Att hålla reda på förändringar av entiteter.
- Att spara förändringar till databasen.

I vårt exempel konfigurerade vi anslutningen genom att göra en override av metoden `OnConfiguring()` och anropa `UseSqlServer()` med vår Connection String.

Vi kollade även på `SqlConnectionStringBuilder` som är en hjälp-klass för att bygga upp en Connection String.

Kom ihåg att `DataSource` anger vilken server och eventuell instans vi ska ansluta till, medan `InitialCatalog` anger vilken databas vi vill använda.

### DbSet

I vår kontextklass skapade vi Properties av den generiska typen `DbSet<T>`.

Exempelvis representerar `DbSet<Blog>` vår samling av bloggar.

Genom dessa Properties inkluderar vi entitetsklasserna i EF Core-modellen och får en ingång till att läsa, lägga till och ta bort entiteter av respektive typ.

Ett `DbSet` är däremot inte samma sak som en vanlig `List<T>` som innehåller alla rader från en tabell i minnet.

Vi använder det istället för att bland annat bygga upp frågor som sedan kan köras mot databasen.

## Conventions

EF Core har ett antal fördefinierade konventioner för hur mappingen mellan C#-modellen och databasen ska göras.

Vi behöver därför inte uttryckligen konfigurera varje detalj i modellen.

Vi såg bland annat följande konventioner:

- Tabellnamnet hämtas normalt från namnet på motsvarande `DbSet`-Property.
- Kolumnnamn motsvarar normalt namnen på entitetsklassens Properties.
- En Property som heter `Id` eller `<ClassName>Id` identifieras automatiskt som Primary Key.
- En enkel Primary Key av typen `int` blir normalt en `IDENTITY`-kolumn i SQL Server.
- Datatyper i C# mappas till lämpliga datatyper i databasen.
- Nullable och non-nullable Properties påverkar om motsvarande kolumner tillåter `NULL`.

Vi kunde exempelvis se skillnaden mellan `int` och `int?`, samt mellan `string` och `string?` när Nullable Reference Types är aktiverat.

EF Core behöver normalt kunna identifiera en Primary Key för varje entitet. Om vi inte följer namnkonventionerna behöver vi själva konfigurera vilken Property eller kombination av Properties som utgör nyckeln.

Vi kommer framöver att titta närmare på hur vi kan åsidosätta dessa konventioner genom egen konfiguration.

## Relationer och Navigation Properties

Vi såg även hur EF Core kan identifiera relationer mellan våra entiteter utifrån hur vi bygger upp våra klasser.

I vårt blogginlägg hade vi både en `BlogId` och en Property av typen `Blog`.

I klassen `Blog` hade vi dessutom en samling av typen `List<Post>`.

På så sätt kunde EF Core identifiera en one-to-many-relation mellan bloggar och blogginlägg och skapa en Foreign Key i databasen.

Properties som refererar till andra entiteter eller samlingar av entiteter kallas **Navigation Properties**.

De gör det möjligt att representera relationerna mellan våra tabeller som relationer mellan objekt i C#.

Att vi har en Navigation Property innebär dock inte automatiskt att all relaterad data hämtas från databasen när vi ställer en fråga.

Vi återkommer till hur vi hämtar relaterad data på kommande lektioner.

## EnsureCreated och EnsureDeleted

För att snabbt kunna experimentera med vår modell använde vi två metoder:

- `Database.EnsureCreated()`
- `Database.EnsureDeleted()`

Med `EnsureCreated()` kan vi skapa en databas och dess tabeller utifrån vår EF Core-modell.

En viktig sak vi upptäckte var att `EnsureCreated()` inte uppdaterar strukturen på en befintlig databas.

Om databasen redan innehåller tabeller kommer metoden inte att lägga till nya tabeller eller kolumner bara för att vi har ändrat vår C#-modell.

Under förmiddagens demonstration kunde vi därför ta bort hela databasen med `EnsureDeleted()` och sedan återskapa den för att se hur våra förändringar i modellen påverkade databasstrukturen.

Detta fungerar bra när vi experimenterar med en modell, men är naturligtvis ingen bra lösning när databasen innehåller data som vi vill behålla.

För det använder vi istället Migrations, som vi gick igenom senare under dagen.

## DbContext Lifetime och Unit of Work

En instans av `DbContext` är normalt avsedd att användas för en avgränsad arbetsuppgift, en så kallad **Unit of Work**.

En typisk Unit of Work kan bestå av följande steg:

1. Skapa en instans av vår kontextklass.
2. Hämta eller lägga till entiteter.
3. Göra eventuella förändringar av entiteterna.
4. Anropa `SaveChanges()` om förändringarna ska sparas.
5. Frigöra kontexten.

I våra exempel skapade vi en ny instans av `BloggingContext` i respektive metod som arbetade mot databasen.

Genom att använda `using` säkerställer vi att kontexten automatiskt anropar `Dispose()` när vi är färdiga med den.

Vi nämnde också att `DbContext` inte är thread-safe och därför inte ska användas samtidigt från flera trådar.

Att skapa en instans av vår kontextklass innebär inte i sig att en databasanslutning öppnas. EF Core hanterar normalt öppning och stängning av anslutningen när den faktiskt behöver kommunicera med databasen.

## Querying Data – LINQ

För att hämta data med EF Core använder vi LINQ, som vi tidigare arbetade med under C#-kursen.

Vi repeterade bland annat:

- `Where()` – filtrering.
- `Select()` – projektion.
- `OrderBy()` och `OrderByDescending()` – sortering.
- `Take()` – begränsning av antalet resultat.
- `ToList()` – hämtar resultatet till en lista.
- `FirstOrDefault()` – hämtar det första resultatet eller ett defaultvärde om inget resultat finns.

Vi såg även hur vanliga strängmetoder som `Contains()` och `StartsWith()` kan användas i våra LINQ-frågor och översättas till motsvarande villkor i SQL.

Vi kan alltså använda många av de LINQ-metoder som vi tidigare använde för att arbeta med samlingar i minnet, men nu för att istället ställa frågor mot en databas.

## IQueryable och IEnumerable

En viktig skillnad mot hur vi tidigare arbetade med LINQ är var själva operationerna utförs.

När vi arbetar med en vanlig lista i C# utförs filtrering, sortering och andra operationer i vår applikation.

När vi arbetar med ett `IQueryable<T>` från EF Core bygger vi istället upp ett uttryck som EF Core kan översätta till en SQL-fråga.

På så sätt kan filtrering, sortering och andra operationer utföras direkt på databasservern.

Det innebär att vi inte behöver hämta alla rader från databasen för att sedan filtrera dem i vår C#-applikation.

Vi behöver däremot vara medvetna om att alla tänkbara C#-uttryck inte nödvändigtvis går att översätta till SQL.

## Deferred Execution

Vi återkom till begreppet **Deferred Execution**, som vi tidigare pratade om i samband med LINQ.

När vi kombinerar exempelvis `Where()`, `OrderByDescending()` och `Take()` bygger vi upp en fråga, men vi har ännu inte skickat den till databasen.

Det är först när vi faktiskt efterfrågar resultatet, exempelvis genom `ToList()`, `FirstOrDefault()` eller genom att iterera över resultatet, som frågan exekveras.

Det är därför stor skillnad mellan att anropa `ToList()` före eller efter en filtrering.

Om vi anropar `ToList()` först hämtar vi datat från databasen och utför den efterföljande filtreringen i C#.

Om vi istället filtrerar innan vi anropar `ToList()` kan filtreringen utföras direkt på databasservern.

Detta knyter an till det vi tidigare pratade om kring set-baserade operationer och att undvika onödig kommunikation mellan klient och server.

Tänk också på att en fråga som exekveras flera gånger kan resultera i flera separata anrop till databasen.

## Inspektera den genererade SQL-koden

EF Core genererar SQL-kod åt oss, men vi kan fortfarande undersöka vilken kod som genereras.

Genom att anropa `ToQueryString()` på vår fråga kan vi få ut en SQL-representation av den utan att exekvera frågan mot databasen.

Vi använde detta för att jämföra våra LINQ-uttryck med motsvarande SQL-kod och se hur exempelvis filtrering, sortering och begränsning av antalet rader översattes.

Vi kunde även se hur EF Core använder SQL-parametrar för värden som skickas in till våra frågor.

Detta knyter an till vår tidigare genomgång av parametriserade frågor och SQL Injection.

Att kunna undersöka den genererade SQL-koden är ett bra sätt att förstå vad EF Core faktiskt gör och att upptäcka potentiella prestandaproblem.

## Insert Data – Add och SaveChanges

För att lägga till en ny blogg i databasen skapade vi först en vanlig instans av klassen `Blog`.

Därefter använde vi:

- `db.Blogs.Add(newBlog)`
- `db.SaveChanges()`

Det är viktigt att förstå skillnaden mellan dessa steg.

När vi skapar ett nytt objekt med `new` är det bara ett vanligt C#-objekt. EF Core känner ännu inte till det.

När vi anropar `Add()` börjar EF Core hålla reda på objektet och markerar det som en ny entitet som ska läggas till.

Det är först när vi anropar `SaveChanges()` som EF Core genererar och skickar motsvarande `INSERT` till databasen.

Vi kan alltså göra flera förändringar i vår kontext innan vi väljer att spara dem.

## Change Tracking

Vi introducerade kort begreppet **Change Tracking**.

EF Core håller reda på vilka entiteter som hanteras av en viss kontext och vilka förändringar som har gjorts av dessa.

Entiteter kan exempelvis börja trackas när vi hämtar dem från databasen eller när vi lägger till dem genom `Add()`.

När vi anropar `SaveChanges()` använder EF Core denna information för att avgöra vilka SQL-operationer som behöver utföras.

Detta är en central del av hur EF Core hanterar CRUD-operationer.

Vi kommer att gå igenom Change Tracking mer detaljerat när vi arbetar vidare med att uppdatera och ta bort befintliga entiteter.

## Synkrona och asynkrona metoder

Vi nämnde även att många av EF Cores metoder finns i både synkrona och asynkrona varianter.

Exempelvis:

- `ToList()` och `ToListAsync()`
- `FirstOrDefault()` och `FirstOrDefaultAsync()`
- `SaveChanges()` och `SaveChangesAsync()`

Databasanrop innebär att vi behöver vänta på att en extern resurs ska utföra ett arbete och returnera ett resultat.

Asynkrona metoder är därför särskilt användbara i exempelvis WPF-applikationer, där vi inte vill blockera UI-tråden medan vi väntar på databasen.

Vi behöver däremot inte asynkrona varianter av exempelvis `Where()` och `OrderBy()`, eftersom dessa endast bygger upp frågan och inte kommunicerar med databasen.

## Code First och Database First

Vi behöver hålla vår EF Core-modell och databasens struktur synkroniserade med varandra.

Det finns två huvudsakliga sätt att arbeta med detta.

### Code First

Vi utgår från vår C#-modell och låter EF Core skapa och uppdatera databasens struktur utifrån modellen.

Vi använder då ett verktyg som kallas **Migrations**.

### Database First

Vi utgår från en befintlig databas och låter EF Core generera motsvarande C#-modell.

Detta kallas **Reverse Engineering**, och processen att generera koden kallas **Scaffolding**.

En viktig grundprincip är att bestämma vilken av dessa som är vår **Source of Truth**.

Vi bör alltså ha en tydlig utgångspunkt för hur förändringar av modellen och databasen ska hanteras, istället för att göra oberoende förändringar på båda ställena.

## EF Core Tools

För att kunna arbeta med Migrations och Scaffolding installerade vi ytterligare ett NuGet-paket:

`Microsoft.EntityFrameworkCore.Tools`

Detta ger oss tillgång till ett antal kommandon som kan köras i Visual Studios **Package Manager Console**.

Denna hittar vi under:

**Tools → NuGet Package Manager → Package Manager Console**

Vi tittade även på hur vi kan använda `Get-Help` för att få information om tillgängliga kommandon och deras parametrar.

Exempelvis:

- `Get-Help EntityFramework`
- `Get-Help Add-Migration`
- `Get-Help Scaffold-DbContext`

När vi arbetar med flera projekt i samma Solution är det viktigt att kontrollera att rätt projekt är valt som Default Project i konsolen och att rätt Startup Project används.

## Migrations

Migrations används för att stegvis skapa och uppdatera en databas utifrån vår EF Core-modell.

Till skillnad från att ta bort och återskapa hela databasen kan vi med Migrations göra förändringar av databasstrukturen utan att i onödan förlora befintlig data.

Vi började med att skapa en första Migration utifrån vår befintliga modell.

### Add-Migration

Kommandot `Add-Migration` skapar en ny Migration med ett namn som vi själva väljer.

EF Core jämför den aktuella modellen med en sparad representation av hur modellen såg ut vid föregående Migration.

Utifrån skillnaderna genereras kod som beskriver vilka förändringar som behöver göras i databasen.

En Migration innehåller bland annat två metoder:

- `Up()` – genomför förändringarna.
- `Down()` – genomför motsvarande förändringar i motsatt riktning.

Vi tittade även på den genererade **Model Snapshot**, som beskriver modellens struktur vid den senaste Migrationen.

Det är alltså inte den aktuella databasstrukturen som jämförs med vår C#-modell när vi skapar en ny Migration, utan den tidigare sparade modellen.

Att skapa en Migration innebär inte i sig att databasen förändras.

### Update-Database

För att applicera våra Migrations på databasen använder vi `Update-Database`.

Om databasen inte finns kan EF Core skapa den och sedan applicera våra Migrations i ordning.

EF Core använder en särskild tabell, `__EFMigrationsHistory`, för att hålla reda på vilka Migrations som redan har applicerats på databasen.

På så sätt behöver endast de förändringar som ännu inte har applicerats genomföras.

Vi såg även hur vi kan ange en specifik Migration som vi vill uppdatera eller återgå till.

### Remove-Migration

Om vi har skapat en Migration som vi inte vill behålla kan vi använda `Remove-Migration` för att ta bort den senaste Migrationen.

Om den redan har applicerats på databasen behöver vi normalt först återställa databasen till föregående Migration.

## Migrations och förändringar av befintlig data

Vi experimenterade med att ändra vår modell och sedan skapa nya Migrations för att se vilken kod EF Core genererade.

En viktig sak att tänka på är att EF Core inte alltid kan avgöra vad vår avsikt med en förändring är.

Om vi exempelvis byter namn på en Property kan EF Core tolka det som att vi har tagit bort en kolumn och lagt till en ny.

Om vi applicerar en sådan Migration riskerar vi att förlora den data som fanns i den ursprungliga kolumnen.

Vi kan därför behöva granska och redigera den genererade koden, exempelvis för att istället använda en operation som byter namn på kolumnen.

Migrations är ett verktyg som hjälper oss att generera förändringar, men vi är fortfarande ansvariga för att kontrollera att förändringarna är korrekta.

Var särskilt uppmärksam på förändringar som tar bort kolumner, tabeller eller på annat sätt kan påverka befintlig data.

Att kunna återgå till en tidigare Migration innebär inte heller automatiskt att data som har tagits bort kan återskapas.

## Migrations och versionshantering

En stor fördel med Migrations är att databasens struktur och förändringar kan versionshanteras tillsammans med resten av vår C#-kod.

Om vi exempelvis delar ett projekt via Git behöver vi inte skicka en ny backupfil av databasen varje gång vi förändrar dess struktur.

En annan utvecklare kan hämta projektet och köra `Update-Database` för att skapa eller uppdatera sin lokala databas.

Migrations beskriver i första hand databasens struktur och förändringar av denna, inte innehållet i databasen.

Det går däremot att även inkludera exempelvis initial data eller testdata i en Migration.

Vid Code First-utveckling är Migrations normalt att föredra framför att använda `EnsureCreated()` och `EnsureDeleted()`.

## Scaffolding – Reverse Engineering

Vi avslutade dagen med att demonstrera hur vi kan generera en EF Core-modell utifrån en befintlig databas.

Detta gjorde vi med kommandot `Scaffold-DbContext` i Package Manager Console.

Kommandot behöver bland annat information om:

- Connection String – vilken databas vi ska ansluta till.
- Provider – vilken typ av databashanterare vi använder.
- Eventuellt vilka tabeller eller Schemas vi vill inkludera.

Vi skapade ett nytt projekt och genererade en modell utifrån schemat `Music` i Everyloop-databasen.

Genom att ange vilket Schema vi ville använda behövde vi inte generera en modell för hela Everyloop-databasen.

EF Core genererade åt oss:

- En kontextklass.
- Entitetsklasser för tabellerna.
- Properties med lämpliga datatyper.
- Navigation Properties utifrån relationerna i databasen.
- Konfiguration för hur modellen ska mappas mot databasen.

Vi såg bland annat att den genererade kontextklassen innehöll metoden `OnModelCreating()`, där mer detaljerad konfiguration av modellen görs.

Vi kommer att gå igenom denna typ av konfiguration närmare på nästa lektion.

När modellen väl hade genererats kunde vi direkt använda samma LINQ-metoder som vi tidigare under dagen använde i vårt bloggexempel för att hämta och filtrera album från Music-databasen.

Vi behövde alltså inte själva skriva alla entitetsklasser eller konfigurera alla relationer.

Tänk även på att granska den genererade koden och att inte checka in Connection Strings som innehåller lösenord eller andra känsliga uppgifter i Git.

## Dokumentation

Under dagen utgick vi från Microsofts officiella dokumentation för Entity Framework Core.

https://learn.microsoft.com/en-us/ef/core/

Dokumentationen innehåller både teoretiska förklaringar och praktiska kodexempel och är en bra referens under resten av kursen.
