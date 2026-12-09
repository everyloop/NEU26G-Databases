
# December 09

**Code-alongs:**  
[L004_ScaffoldedMusic](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L004_ScaffoldedMusic)  
[L005_ModelConfiguration](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L005_ModelConfiguration)  

## Innehållsförteckning

- [Model Configuration](#model-configuration)
- [Conventions, Data Annotations och Fluent API](#conventions-data-annotations-och-fluent-api)
- [Konfiguration med Fluent API](#konfiguration-med-fluent-api)
- [Konfiguration av Entity Types](#konfiguration-av-entity-types)
- [Konfiguration av Properties](#konfiguration-av-properties)
- [Datatyper och lagringsutrymme](#datatyper-och-lagringsutrymme)
- [Konfiguration av Primary Keys](#konfiguration-av-primary-keys)
- [Validering i applikationen och databasen](#validering-i-applikationen-och-databasen)
- [Relationer i EF Core](#relationer-i-ef-core)
  - [One-to-Many](#one-to-many)
  - [Many-to-Many](#many-to-many)
- [Spara relaterade entiteter](#spara-relaterade-entiteter)
- [Loading Related Data](#loading-related-data)
  - [Eager Loading](#eager-loading)
  - [Filtered Include](#filtered-include)
  - [Explicit Loading](#explicit-loading)
  - [Lazy Loading](#lazy-loading)
- [Change Tracking och Relationship Fixup](#change-tracking-och-relationship-fixup)
- [Praktisk demonstration – Album Search](#praktisk-demonstration--album-search)
- [DebuggerDisplay](#debuggerdisplay)

---

## Model Configuration

EF Core behöver en modell som beskriver hur våra entitetsklasser och deras Properties ska mappas mot databasen.

I måndags förlitade vi oss huvudsakligen på EF Cores inbyggda konventioner. Idag tittade vi närmare på hur vi själva kan konfigurera denna mapping.

Det är viktigt att förstå att modellen inte bara används för att skapa databaser. EF Core behöver även modellen för att kunna generera korrekta SQL-frågor när vi läser och skriver data i en befintlig databas.

Vi skapade en ny modell med entitetsklasserna `Student` och `Course` samt kontextklassen `ConfigDemoContext`, som vi använde för att experimentera med olika konfigurationer.

## Conventions, Data Annotations och Fluent API

Det finns tre olika nivåer av konfiguration i EF Core:

- **Conventions** – fördefinierade regler som används automatiskt om vi inte anger något annat.
- **Data Annotations (Mapping Attributes)** – konfiguration genom attribut på våra klasser och Properties.
- **Fluent API** – konfiguration genom metodanrop i vår kontextklass.

Dessa har följande prioritetsordning, från högst till lägst:

1. Fluent API
2. Data Annotations
3. Conventions

Om vi konfigurerar samma sak på flera olika sätt kommer alltså Fluent API att ha företräde.

Vi demonstrerade detta genom att ange olika tabellnamn för samma entitetsklass med Data Annotations respektive Fluent API.

Data Annotations kan vara ett enkelt och lättläst sätt att konfigurera modellen, eftersom konfigurationen finns direkt vid den klass eller Property som den gäller.

Fluent API är däremot mer kraftfullt och gör det möjligt att hålla konfigurationen separat från själva entitetsklasserna.

Det finns konfigurationer som endast kan göras med Fluent API.

Vi behöver inte memorera alla attribut och metoder. Det viktiga är att förstå principen och veta var vi hittar de olika konfigurationsalternativen i dokumentationen.

## Konfiguration med Fluent API

För att konfigurera modellen med Fluent API gör vi en override av metoden `OnModelCreating()` i vår kontextklass.

Vi får då tillgång till ett `ModelBuilder`-objekt som vi använder för att konfigurera modellen.

Det är viktigt att skilja på de två metoderna:

- `OnConfiguring()` – konfiguration av kontexten, exempelvis Database Provider och Connection String.
- `OnModelCreating()` – konfiguration av själva modellen och dess mapping mot databasen.

Genom `modelBuilder.Entity<Student>()` får vi tillgång till konfigurationen för entitetstypen `Student`.

Vi såg också hur Fluent API använder **Method Chaining**, där vi kan kedja ihop flera metodanrop istället för att upprepa samma kod.

Många av metoderna returnerar samma Builder-objekt som vi precis har konfigurerat, vilket gör att vi direkt kan fortsätta med nästa konfiguration.

När vi exempelvis anropar `Property()` får vi istället tillbaka en Builder för en specifik Property, med andra konfigurationsmöjligheter.

## Konfiguration av Entity Types

En C#-klass kan inkluderas i EF Core-modellen på flera olika sätt:

- Genom en `DbSet<T>`-Property i kontextklassen.
- Genom explicit konfiguration med `modelBuilder.Entity<T>()`.
- Genom Navigation Properties från andra entitetsklasser.

Vi behöver alltså inte nödvändigtvis ha en DbSet för varje entitetstyp som ingår i modellen.

Vi kan även uttryckligen exkludera klasser från modellen.

### Tabellnamn och Schema

Som standard används normalt namnet på vår DbSet som tabellnamn.

Om vi vill använda ett annat namn eller Schema kan vi konfigurera detta med:

- Data Annotations: `[Table(...)]`
- Fluent API: `ToTable()`

I demonstrationen mappade vi exempelvis klassen `Student` mot tabellen `Skola.Skolbarn`.

Namnet på vår C#-klass behöver alltså inte vara samma som namnet på tabellen i databasen.

Detta är särskilt användbart när vi arbetar mot befintliga databaser där namnkonventionerna kanske skiljer sig från dem vi vill använda i vår C#-kod.

### Mapping mot andra databasobjekt

Vi nämnde även att EF Core kan mappa entitetstyper mot exempelvis Views och Table-Valued Functions.

Vi återkom här till fördelarna med vyer på databassidan.

Genom att använda en vy kan vi exempelvis begränsa en applikations åtkomst till en viss del av datat utan att ge den direkta läsrättigheter till alla bakomliggande tabeller.

Vi vill också i möjligaste mån låta databasservern bearbeta datat och endast skicka den information som applikationen faktiskt behöver.

## Konfiguration av Properties

Som standard inkluderas publika Properties med getter och setter i modellen.

Vi kan däremot konfigurera hur enskilda Properties ska hanteras.

### Exkludera Properties

Alla Properties i en entitetsklass behöver inte motsvara kolumner i databasen.

Vi kan exkludera en Property genom:

- Data Annotations: `[NotMapped]`
- Fluent API: `Ignore()`

I demonstrationen exkluderade vi `PhoneNumber` och `Email` på dessa två olika sätt.

Dessa Properties finns fortfarande kvar i våra C#-objekt och kan användas av applikationen, men EF Core kommer inte att läsa eller spara deras värden i databasen.

Det kan exempelvis vara användbart för information som endast behövs under programmets körning.

### Kolumnnamn

Vi kan även använda andra namn på kolumnerna än på motsvarande Properties.

- Data Annotations: `[Column(...)]`
- Fluent API: `HasColumnName()`

Vi mappade exempelvis `FirstName` och `LastName` mot kolumnerna `Förnamn` respektive `Efternamn`.

## Datatyper och lagringsutrymme

EF Core väljer automatiskt lämpliga datatyper i databasen utifrån våra C#-datatyper.

Exempelvis mappas normalt:

| C# | SQL Server |
| --- | --- |
| `int` | `int` |
| `string` | `nvarchar(max)` |
| `DateTime` | `datetime2` |
| `DateOnly` | `date` |
| `bool` | `bit` |

Den automatiskt valda datatypen är däremot inte alltid den mest lämpliga för den information vi vill lagra.

Vi kan därför konfigurera bland annat:

- Exakt datatyp i databasen.
- Maximal längd på strängar.
- Unicode eller non-Unicode.
- Precision och Scale.
- Om en kolumn ska tillåta NULL.

Vi tittade exempelvis på hur vi med `HasColumnType()` kan ange en specifik SQL Server-datatyp, såsom `varchar(200)`.

Vi kan också konfigurera egenskaper som maximal längd och Unicode-stöd separat och låta vår Database Provider välja en lämplig datatyp utifrån dessa.

Det senare gör att konfigurationen inte behöver vara lika beroende av en specifik databashanterare.

### Precision och Scale

Vi repeterade hur datatypen `decimal` fungerar i SQL Server.

- **Precision** – det totala antalet siffror.
- **Scale** – antalet siffror efter decimaltecknet.

Exempelvis innebär `decimal(5,2)` att vi kan lagra fem siffror totalt, varav två efter decimaltecknet.

Precision kan även konfigureras för vissa datum- och tidsdatatyper, där den istället påverkar precisionen för bråkdelar av sekunder.

### Required och Optional

EF Core använder bland annat information om nullable och non-nullable datatyper för att avgöra om en kolumn ska tillåta NULL.

Vi kan även konfigurera detta uttryckligen med exempelvis `[Required]` eller `IsRequired()`.

Kom ihåg att välja datatyper och begränsningar utifrån vilken information som faktiskt ska lagras, istället för att alltid förlita er på standardinställningarna.

## Konfiguration av Primary Keys

Enligt EF Cores konventioner identifieras normalt en Property som heter `Id` eller `<ClassName>Id` som Primary Key.

Om vi vill använda en annan Property som nyckel kan vi konfigurera detta med:

- Data Annotations: `[Key]`
- Fluent API: `HasKey()`

Vi kan även konfigurera en **Composite Primary Key**, där flera Properties tillsammans utgör nyckeln.

Med Data Annotations används då attributet `[PrimaryKey(...)]` på själva klassen, istället för `[Key]` på en enskild Property.

Vi repeterade även att en Primary Key och en IDENTITY-kolumn inte är samma sak, även om EF Core normalt kombinerar dessa när vi använder en enkel heltalsnyckel i SQL Server.

När vi lägger till en ny entitet med en automatiskt genererad nyckel behöver vi normalt inte själva ange dess ID.

Efter `SaveChanges()` kan vi läsa det ID som databasen har genererat direkt från vårt C#-objekt.

## Validering i applikationen och databasen

Vi återkom till varför vi behöver integritetsvillkor i databasen även när vi arbetar med ett ORM-verktyg.

Att vi konfigurerar en begränsning i EF Core-modellen innebär inte nödvändigtvis att motsvarande värde automatiskt valideras när vi tilldelar en C#-Property ett värde.

Vi kan exempelvis fortfarande tilldela en sträng ett värde som är längre än vad motsvarande kolumn i databasen tillåter.

Felet kan då uppstå först när vi anropar `SaveChanges()`.

Validering i applikationen och validering i databasen har delvis olika syften:

- **Applikationen** – ge användaren snabb och begriplig återkoppling och undvika onödiga databasanrop.
- **Databasen** – säkerställa dataintegriteten oavsett vilken applikation eller användare som försöker förändra datat.

En databas kan leva kvar i en verksamhet betydligt längre än de applikationer som använder den. Under databasens livstid kan flera olika applikationer utvecklas och ersättas.

Vi vill därför inte vara beroende av att alla nuvarande och framtida applikationer implementerar exakt samma validering.

**Databasen ska vara den slutgiltiga garanten för dataintegriteten.**

## Relationer i EF Core

Vi fortsatte med att titta på hur EF Core kan identifiera och hantera relationer mellan entiteter.

I en relationell databas representeras relationer genom nycklar och kopplingstabeller.

I vår objektorienterade modell kan vi istället representera dessa genom referenser till andra objekt eller samlingar av objekt, så kallade **Navigation Properties**.

### One-to-Many

Vi började med att skapa en modell där en kurs kunde ha flera studenter.

Genom att lägga till en `List<Student>` i klassen `Course` kunde EF Core identifiera en one-to-many-relation.

Vi såg att EF Core kunde skapa en Foreign Key-kolumn i studenttabellen även om vi inte uttryckligen hade skapat motsvarande Property i vår C#-klass.

EF Core kan alltså hantera information internt i modellen som inte har någon motsvarande Property i entitetsklassen.

Sådana Properties kallas **Shadow Properties**.

### Many-to-Many

Därefter förändrade vi modellen så att en student även kunde gå flera kurser.

Vi hade då:

- En `List<Student>` i klassen `Course`.
- En `List<Course>` i klassen `Student`.

EF Core identifierade detta som en many-to-many-relation och skapade automatiskt en kopplingstabell i databasen.

Vi undersökte resultatet i ett databasdiagram i SSMS och kunde se att kopplingstabellen hade precis den struktur som vi tidigare lärt oss att skapa manuellt:

- Två Foreign Keys.
- En Composite Primary Key bestående av dessa två kolumner.

Vi behövde alltså inte själva skapa en separat entitetsklass för kopplingstabellen i detta exempel.

Om vi däremot behöver lagra ytterligare information om själva relationen kan vi även representera kopplingstabellen med en egen entitetsklass. (T.ex LagerSaldo i labb1, som förutom bok&butik lagrade antal)

## Spara relaterade entiteter

Vi skapade två studenter och två kurser som vanliga C#-objekt.

Genom att lägga in referenser till studentobjekten i kursernas respektive listor kunde vi beskriva vilka studenter som gick vilka kurser.

Vi anropade sedan `Add()` för de två kurserna och därefter `SaveChanges()`.

EF Core kunde då automatiskt:

- Lägga till de två kurserna.
- Lägga till de två studenterna.
- Hämta de ID-värden som genererades av databasen.
- Lägga till motsvarande rader i kopplingstabellen.

Vi behövde inte uttryckligen anropa `Add()` för varje student eller själva hantera vilka ID-värden som skulle användas i kopplingstabellen.

EF Core kunde följa referenserna mellan objekten och identifiera vilka nya entiteter och relationer som behövde sparas.

Det är ett bra exempel på hur ett ORM-verktyg överbryggar skillnaden mellan den objektorienterade och den relationella representationen av data.

## Loading Related Data

När vi hämtar en entitet från databasen laddar EF Core som standard inte automatiskt all relaterad data.

Vi fortsatte med den scaffoldade modellen för Music-schemat i Everyloop-databasen.

När vi hämtade album kunde vi läsa exempelvis albumets titel och `ArtistId`, men motsvarande `Artist`-objekt och samlingen `Tracks` var inte automatiskt inlästa.

Om EF Core automatiskt skulle följa alla relationer skulle en enkel fråga potentiellt kunna resultera i att stora delar av databasen laddades in i minnet.

Det finns tre huvudsakliga strategier för att hämta relaterad data:

| Strategi | När hämtas relaterad data? |
| --- | --- |
| Eager Loading | Som en del av den ursprungliga frågan. |
| Explicit Loading | När vi uttryckligen begär den vid ett senare tillfälle. |
| Lazy Loading | Automatiskt när vi försöker komma åt den. |

Vilken strategi som är lämplig beror på hur och när applikationen behöver informationen.

### Eager Loading

Med Eager Loading anger vi redan när vi bygger upp vår LINQ-fråga vilken relaterad data vi vill få med.

Vi använder framför allt två metoder:

- `Include()` – inkluderar relaterade entiteter.
- `ThenInclude()` – inkluderar ytterligare relaterade entiteter från en tidigare Include.

Vi använde exempelvis `Include()` för att hämta både artist och låtar tillsammans med våra album.

Med `ThenInclude()` kunde vi sedan även inkludera genren för respektive låt.

Vi kan använda flera `Include()` för att följa olika relationer från samma entitet.

Med `ToQueryString()` kunde vi undersöka hur EF Core genererade SQL-frågor med JOIN-operationer för att hämta den efterfrågade informationen.

Trots att vi i C# arbetar med objekt och referenser är det alltså fortfarande vanliga SQL-frågor som exekveras på databasservern.

Eager Loading är särskilt lämpligt när vi redan från början vet vilken relaterad information vi behöver.

### Filtered Include

Vi behöver inte alltid inkludera alla entiteter i en relaterad samling.

Vi kan även filtrera vilka entiteter som ska inkluderas genom exempelvis `Where()` inuti en `Include()`.

I demonstrationen hämtade vi album tillsammans med endast de låtar som var kortare än tre minuter.

Det är viktigt att skilja på:

- Ett `Where()` på den ursprungliga frågan, som avgör vilka album vi hämtar.
- Ett `Where()` inuti `Include()`, som avgör vilka låtar vi inkluderar för respektive album.

Att vi filtrerar låtarna innebär alltså inte i sig att vi filtrerar bort album som saknar matchande låtar.

Filtered Include kan vara användbart för att undvika att hämta mer relaterad data än applikationen behöver.

### Explicit Loading

Med Explicit Loading hämtar vi istället relaterad data vid ett senare tillfälle, genom ett separat databasanrop.

Vi utgår då från en specifik entitet som vi redan har hämtat och använder `Entry()` på vår kontext.

Därefter använder vi någon av följande metoder:

- `Collection()` – för en Navigation Property som representerar en samling av entiteter.
- `Reference()` – för en Navigation Property som representerar en enskild entitet.

Slutligen använder vi `Load()` för att hämta informationen.

För ett album kan vi exempelvis använda `Collection()` för att hämta dess låtar och `Reference()` för att hämta dess artist.

Explicit Loading är särskilt användbart när vi inte i förväg vet vilken relaterad information användaren kommer att behöva.

Vi kan exempelvis först visa en lista över album och sedan hämta låtarna först när användaren väljer ett specifikt album.

### Lazy Loading

Lazy Loading innebär att relaterad data hämtas automatiskt när vi försöker komma åt en Navigation Property som ännu inte har laddats.

Detta kräver ytterligare konfiguration i EF Core.

Fördelen är att vi inte behöver skriva uttryckliga anrop för att hämta relaterad data.

Nackdelen är att det kan bli svårare att se när applikationen faktiskt kommunicerar med databasen.

En till synes enkel loop som läser Properties från olika objekt kan exempelvis resultera i ett stort antal separata databasanrop.

Detta kan leda till det som brukar kallas **N+1 Query Problem**.

Vi kommer därför huvudsakligen att använda Eager Loading och Explicit Loading under kursen, eftersom dessa gör det tydligare när och vilken data vi hämtar.

## Change Tracking och Relationship Fixup

Vi såg ytterligare en konsekvens av att EF Core håller reda på de entiteter som har hämtats inom en kontext.

Vi gjorde två separata frågor:

1. Hämtade alla album.
2. Hämtade alla låtar.

Efter den första frågan hade våra album inga inlästa låtar.

Efter den andra frågan kunde vi däremot se att låtarna automatiskt hade kopplats till respektive album genom deras Navigation Properties.

EF Core kunde identifiera vilka entiteter som hörde ihop utifrån deras nycklar.

Detta kallas **Relationship Fixup**.

Relaterade entiteter behöver alltså inte nödvändigtvis hämtas i samma SQL-fråga för att EF Core ska kunna koppla ihop dem i minnet.

Detta gäller inom den aktuella kontexten. Varje DbContext har sin egen Change Tracking.

En viktig konsekvens är att innehållet i en Navigation Property inte nödvändigtvis representerar all motsvarande data i databasen.

Om vi exempelvis läser `album.Tracks.Count` får vi antalet låtar som för närvarande finns i samlingen, vilket inte nödvändigtvis är samma sak som det totala antalet låtar för albumet i databasen.

En tom lista behöver alltså inte betyda att det saknas relaterad data i databasen. Det kan helt enkelt betyda att vi ännu inte har hämtat den.

Vi kommer att fördjupa oss ytterligare i Change Tracking på kommande lektioner.

## Praktisk demonstration – Album Search

För att demonstrera ett praktiskt användningsområde för Explicit Loading byggde vi en liten konsolapplikation.

Applikationen:

1. Frågade användaren efter en söksträng.
2. Hämtade maximalt 20 album vars titlar matchade söksträngen.
3. Visade en numrerad lista över resultaten.
4. Lät användaren välja ett album.
5. Hämtade och presenterade låtarna för det valda albumet.

Vi behövde alltså inte hämta låtarna för samtliga album som matchade sökningen, eftersom användaren endast ville se låtarna för ett av dem.

Detta är ett vanligt mönster i grafiska applikationer, där användaren först får en översikt och sedan kan välja ett objekt för att visa mer detaljerad information.

Fundera på hur samma princip kan användas i era WPF-applikationer i laborationen.

**Utgå från vilken information användaren behöver vid ett visst tillfälle, istället för att försöka ladda in hela databasen när applikationen startar.**

(För en relativt liten databas som everyloop.music så är det kanske inte ett uppenbart problem att läsa in all data från databasen till minnet - även om det är ineffektivt. Men det är inte skalbart, och för större databaser så blir det arbetssättet helt ohanterligt.)

## DebuggerDisplay

Under demonstrationen tittade vi även på ett användbart C#-attribut som inte är specifikt för EF Core.

Med `[DebuggerDisplay(...)]` kan vi konfigurera hur instanser av en klass presenteras i Visual Studios debugger.

Vi använde detta för att direkt kunna se ett albums titel och antalet inlästa låtar utan att behöva expandera varje enskilt objekt i debuggern.

Det kan vara särskilt användbart när vi arbetar med större samlingar av objekt och vill undersöka deras innehåll och relationer.

Attributet påverkar inte hur objekten lagras i databasen, utan är endast ett hjälpmedel vid debugging.
