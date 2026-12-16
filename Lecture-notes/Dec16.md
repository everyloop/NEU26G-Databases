
# December 16

**Code-alongs:**  
[CompanyDemo.Domain](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/CompanyDemo.Domain)  
[CompanyDemo.Infrastructure](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/CompanyDemo.Infrastructure)  
[CompanyDemo.Presentation](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/CompanyDemo.Presentation)  

## Innehållsförteckning

- [CompanyDemo](#companydemo)
- [Layered Architecture](#layered-architecture)
- [Database First och projektstruktur](#database-first-och-projektstruktur)
- [User Secrets](#user-secrets)
- [MVVM och databindning](#mvvm-och-databindning)
- [Projection – anpassa data efter behov](#projection--anpassa-data-efter-behov)
- [Filtrering och val av region](#filtrering-och-val-av-region)
- [Commands och öppna nya fönster](#commands-och-öppna-nya-fönster)
- [Asynkrona databasanrop](#asynkrona-databasanrop)
- [Fortsatt övning](#fortsatt-övning)
- [Sammanfattning](#sammanfattning)

---

## CompanyDemo

Under dagens lektion byggde vi en WPF-applikation som använder Company-schemat i vår Everyloop-databas.

Syftet var framför allt att knyta ihop det vi tidigare lärt oss om C#, WPF, MVVM, SQL och Entity Framework Core i ett gemensamt projekt.

Applikationen visar en sammanställning av företagets ordrar, med möjlighet att filtrera dem utifrån region och öppna ett separat fönster för en vald order.

## Layered Architecture

Vi tittade på hur vi kan strukturera en applikation genom att dela upp den i olika lager med olika ansvarsområden.

Vi skapade en Solution med tre separata projekt:

| Projekt | Ansvarsområde |
| --- | --- |
| CompanyDemo.Domain | Domänklasser och eventuell affärslogik. |
| CompanyDemo.Infrastructure | Databasåtkomst och konfiguration av EF Core. |
| CompanyDemo.Presentation | Användargränssnitt, Views och ViewModels. |

Beroendena mellan projekten ser i vårt exempel ut så här:

`Presentation → Infrastructure → Domain`

Domain och Infrastructure skapades som Class Libraries, medan Presentation är en körbar WPF-applikation.

Genom Project References kan ett projekt använda kod från andra projekt i samma Solution.

Fördelarna med att dela upp applikationen på detta sätt är bland annat:

- Tydligare ansvarsområden.
- Enklare underhåll och felsökning.
- Bättre möjligheter till testning.
- Möjlighet att återanvända kod.

Vi skulle exempelvis kunna skapa en Console Application som använder samma Domain- och Infrastructure-projekt som vår WPF-applikation.

Detta är ett exempel på Layered Architecture, inte det enda sättet att strukturera en applikation.

## Database First och projektstruktur

Vi repeterade hur vi med Scaffolding kan generera entitetsklasser och en DbContext utifrån en befintlig databas.

Efter att koden genererats flyttade vi entitetsklasserna till Domain-projektet, medan vår `CompanyContext` fick ligga kvar i Infrastructure.

Genom att använda Fluent API för konfigurationen av EF Core kan vi hålla våra domänklasser fria från EF Core-specifik kod.

Vi skiljde även på:

- **Project Reference** – gör kod från ett annat projekt tillgänglig.
- **Namespace och using** – hjälper oss att organisera och referera till klasser.

## User Secrets

Vi pratade om vikten av att inte hårdkoda känslig information i våra applikationer.

Exempel på information som behöver hanteras försiktigt är:

- Connection Strings som innehåller inloggningsuppgifter.
- Lösenord.
- API-nycklar.

Det räcker inte att kompilera ett program för att dölja informationen. Det går att dekompilera program och undersöka deras innehåll.

Vi vill inte heller att känslig information checkas in i Git eller hamnar i loggfiler.

Under utveckling kan vi i .NET använda **User Secrets**.

Genom att högerklicka på ett projekt i Visual Studio och välja Manage User Secrets får vi tillgång till en lokal `secrets.json`-fil.

Filen ligger utanför projektmappen och kopplas till projektet genom ett `UserSecretsId` i projektfilen.

Med `ConfigurationBuilder` och `AddUserSecrets()` kan vi läsa in informationen från C#-koden.

I vårt exempel sparade vi servernamn och databasnamn i User Secrets och använde `SqlConnectionStringBuilder` för att bygga vår Connection String.

När någon annan klonar projektet behöver personen konfigurera sina egna lokala värden.

User Secrets är framför allt ett hjälpmedel under utveckling. Informationen är inte krypterad och i produktionsmiljöer används ofta andra lösningar för hantering av hemligheter.

Det viktigaste är inte vilken specifik teknik vi använder, utan att vi är medvetna om hur vi hanterar känslig information.

## MVVM och databindning

Vi repeterade flera koncept från C#-kursen när vi byggde användargränssnittet.

- **DataContext** – objektet som våra Bindings utgår ifrån.
- **ItemsSource** – samlingen av objekt som en kontroll ska visa.
- **SelectedItem** – objektet som användaren för tillfället har valt.
- **ObservableCollection** – en samling som meddelar användargränssnittet när dess innehåll förändras.
- **INotifyPropertyChanged** – används för att meddela användargränssnittet när en Property förändras.

Vi återanvände vår `ViewModelBase` från C#-kursen och skapade en `MainWindowViewModel`.

Med hjälp av EF Core hämtade vi information från databasen till vår ViewModel, som i sin tur tillhandahåller informationen till användargränssnittet genom databindning.

Vi tittade även på hur vi med `d:DataContext` och `d:DesignInstance` kan ge Visual Studio information om vår ViewModel redan i designläget, vilket bland annat ger bättre IntelliSense när vi skriver våra Bindings.

## Projection – anpassa data efter behov

Till en början hämtade vi Order-entiteter direkt från databasen och presenterade dem i en DataGrid.

Men informationen vi vill presentera för användaren behöver inte motsvara strukturen på en tabell i databasen.

Vi skapade därför en separat klass, `OrderSummary`, som innehåller precis den information vi vill visa:

- Ordernummer och datum.
- Kundens företagsnamn.
- Stad och land.
- Antal orderrader.
- Orderns totala värde.

Med LINQ-metoden `Select()` kan vi projicera resultatet av vår fråga till instanser av denna klass.

Vi repeterade därmed skillnaden mellan:

- `Where()` – filtrerar vilka objekt som ska ingå.
- `Select()` – bestämmer vilken information som ska returneras och i vilken form.

Vi använde även Navigation Properties tillsammans med `Count()` och `Sum()` för att beräkna antal orderrader och ordervärde, inklusive eventuella rabatter.

EF Core kan översätta dessa uttryck till SQL, så att beräkningarna utförs i databasen istället för att vi behöver hämta alla orderrader och göra beräkningarna i C#.

När vi projicerar information på detta sätt behöver vi inte heller använda `Include()` enbart för att komma åt värden via Navigation Properties i vår fråga.

Detta är samma grundläggande tanke som när vi tidigare arbetade med Views i SQL: hur informationen lagras och hur vi vill presentera den är två olika saker.

Vi anpassade därefter vår DataGrid genom att själva definiera kolumner, rubriker, formatering och styling.

## Filtrering och val av region

Istället för att alltid läsa in samtliga ordrar lade vi till en ComboBox där användaren kan välja region.

Med `Select()` och `Distinct()` hämtade vi de unika regionerna från databasen.

Vi använde sedan databindning för att koppla ComboBoxens SelectedItem till vår ViewModels `SelectedRegion`.

När användaren väljer en annan region:

1. SelectedRegion uppdateras.
2. En ny fråga ställs till databasen.
3. Ordrarna för den valda regionen hämtas.
4. Användargränssnittet meddelas om att Orders har uppdaterats.

Vi fick ett praktiskt exempel på varför ordningen är viktig när vi anropar `RaisePropertyChanged()`.

Om vi meddelar användargränssnittet innan vi faktiskt har uppdaterat informationen riskerar det att läsa de gamla värdena.

Genom att filtrera redan i databasfrågan undviker vi också att läsa in mer information än användaren behöver.

## Commands och öppna nya fönster

Vi repeterade vår implementation av `RelayCommand` från C#-kursen.

Interfacet `ICommand` innehåller:

- `Execute()` – utför operationen.
- `CanExecute()` – avgör om operationen för tillfället är tillgänglig.
- `CanExecuteChanged` – meddelar att förutsättningarna för operationen kan ha förändrats.

Vi skapade ett Command för att öppna ett detaljfönster för den valda ordern.

Knappen ska endast vara tillgänglig när användaren har markerat en order i vår DataGrid.

Genom att anropa `RaiseCanExecuteChanged()` när `SelectedOrder` förändras kan vi få användargränssnittet att utvärdera detta på nytt.

Vi tittade också på hur vi med en `Action` kan låta vår ViewModel initiera en operation som implementeras i fönstrets Code Behind.

På så sätt behöver vår ViewModel inte själv skapa eller känna till det specifika WPF-fönstret.

MVVM innebär alltså inte att all Code Behind måste undvikas. Kod som specifikt hanterar användargränssnittet kan fortfarande höra hemma där.

## Asynkrona databasanrop

För att hålla dagens demonstration enklare använde vi synkrona databasanrop.

I en grafisk applikation bör vi däremot normalt använda asynkrona databasanrop för att undvika att blockera UI-tråden medan vi väntar på databasen.

EF Core tillhandahåller bland annat:

- `ToListAsync()`
- `FirstOrDefaultAsync()`
- `AnyAsync()`
- `SaveChangesAsync()`

Vi behöver samtidigt fundera på varifrån vi initierar dessa operationer.

Konstruktorer och Property-setters kan inte själva deklareras som `async`, vilket innebär att vi behöver hantera asynkron laddning på andra sätt, exempelvis genom asynkrona metoder, Commands eller lämpliga events.

Här får ni möjlighet att återanvända det vi lärde oss om asynkron programmering under C#-kursen.

## Fortsatt övning

Vi kom så långt att vi kunde välja en order och öppna ett separat detaljfönster.

Som fortsatt övning kan ni färdigställa detta fönster:

- Skicka med Id för den valda ordern när fönstret öppnas.
- Hämta orderraderna för just den ordern.
- Presentera exempelvis produktnamn, leverantör, antal, pris och rabatt.
- Använd en separat ViewModel för detaljfönstret.
- Fundera på hur databasanropen kan göras asynkrona.

Mycket av det ni behöver för att lösa detta har vi redan använt i dagens code-along eller under tidigare lektioner.

## Sammanfattning

Under kursen har vi arbetat med flera olika delar av utveckling mot databaser.

Dagens demonstration visar hur dessa delar kan samverka i en applikation:

- SQL Server ansvarar för lagring, relationer och dataintegritet.
- Entity Framework Core hjälper oss att kommunicera med databasen från C#.
- LINQ låter oss filtrera, projicera och sammanställa information.
- Våra ViewModels anpassar informationen efter användargränssnittets behov.
- WPF och MVVM låter användaren interagera med informationen.

Vi har gått från att skriva SQL-frågor direkt i SSMS till att bygga applikationer där användaren inte behöver känna till hur databasen är uppbyggd eller vilken SQL-kod som exekveras.

Samtidigt är förståelsen för databasen fortfarande lika viktig, även när vi använder ett ORM som Entity Framework Core.

Målet är inte att memorera alla metoder, inställningar och designmönster vi har tittat på, utan att förstå vilka problem de löser, när de är användbara och hur de olika delarna hänger ihop.

När ni arbetar vidare med labb 2, försök att bygga en funktion i taget och testa att den fungerar innan ni går vidare. Använd dokumentationen, tidigare kodexempel, debuggern och SQL-logging för att undersöka vad som händer när något inte fungerar som förväntat.
