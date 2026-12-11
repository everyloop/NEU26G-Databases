
# December 11

**Code-alongs:**  
[L006_DataGrid_and_TreeView](https://github.com/everyloop/NEU26G-Databases/tree/main/Code-alongs/L006_DataGrid_and_TreeView)  

## Innehållsförteckning

- [EF Core och WPF](#ef-core-och-wpf)
- [DataGrid](#datagrid)
  - [Automatiskt genererade kolumner](#automatiskt-genererade-kolumner)
  - [Definiera egna kolumner](#definiera-egna-kolumner)
  - [Redigering och sparande av data](#redigering-och-sparande-av-data)
  - [Konfiguration av DataGrid](#konfiguration-av-datagrid)
- [List och ObservableCollection](#list-och-observablecollection)
- [TreeView](#treeview)
  - [DisplayMemberPath](#displaymemberpath)
  - [HierarchicalDataTemplate](#hierarchicaldatatemplate)
  - [Binding och relaterad data](#binding-och-relaterad-data)
  - [TextBlock, Run och Binding Mode](#textblock-run-och-binding-mode)
- [Kombinera TreeView och DataGrid](#kombinera-treeview-och-datagrid)
- [När ska vi hämta data?](#när-ska-vi-hämta-data)
- [Koppling till laborationen](#koppling-till-laborationen)

---

## EF Core och WPF

Idag kombinerade vi det vi lärt oss om Entity Framework Core med våra tidigare kunskaper om WPF från C#-kursen.

Vi skapade ett nytt WPF-projekt och använde scaffolding för att generera en modell utifrån Music-schemat i Everyloop-databasen.

Vi tittade framför allt på två användbara WPF-komponenter för presentation av data:

- **DataGrid** – presenterar data i form av rader och kolumner.
- **TreeView** – presenterar data i en hierarkisk trädstruktur med expanderbara noder.

Precis som med exempelvis ListBox och ComboBox kan vi använda `ItemsSource` för att koppla en samling av objekt till dessa komponenter.

I dagens demonstration arbetade vi huvudsakligen med Code Behind för att fokusera på komponenternas funktionalitet, men samma principer kan användas tillsammans med MVVM och Data Binding.

Vi repeterade även hur `x:Name` i XAML gör att vi får en referens till komponenten i vår Code Behind, genom den automatiskt genererade delen av vår partial class.

Genom att prenumerera på fönstrets `Loaded`-event kunde vi hämta data från databasen när fönstret laddades.

## DataGrid

En DataGrid är en komponent som presenterar en samling objekt i tabellform.

Vi började med att hämta alla låtar från musikdatabasen med EF Core och tilldela resultatet till komponentens `ItemsSource`.

Varje objekt i samlingen representeras då av en rad i tabellen.

### Automatiskt genererade kolumner

Som standard genererar en DataGrid automatiskt kolumner utifrån de publika Properties som finns på objekten i samlingen.

Det är viktigt att förstå att dessa kolumner baseras på våra C#-objekt, inte direkt på tabellstrukturen i databasen.

Vi fick därför även kolumner för Navigation Properties som `Album`, `Genre` och `MediaType`.

Om vi inte har laddat in den relaterade datan kan dessa vara tomma. Om vi har laddat in den kan vi istället få namnet på objektets datatyp, eftersom det är vad standardimplementationen av `ToString()` returnerar.

Normalt vill vi själva bestämma vilken information som ska visas för användaren.

### Definiera egna kolumner

Genom att sätta `AutoGenerateColumns="False"` kan vi stänga av den automatiska genereringen och istället definiera våra egna kolumner i XAML.

Det finns flera olika typer av kolumner, bland annat:

- `DataGridTextColumn`
- `DataGridCheckBoxColumn`
- `DataGridComboBoxColumn`
- `DataGridTemplateColumn`

Med en `DataGridTemplateColumn` kan vi själva definiera hur innehållet i en cell ska presenteras, exempelvis om vi vill ha flera komponenter eller knappar i samma cell.

I vår demonstration använde vi textkolumner för att visa låtens namn, albumnamn och längd.

När vi använder Binding i en kolumndefinition gäller bindningen det enskilda objekt som representeras av respektive rad.

Vi kan även följa referenser mellan objekt, exempelvis genom att binda mot `Album.Title` istället för en Property direkt på ett Track-objekt.

Det förutsätter dock att motsvarande Album-objekt har laddats in, vilket vi i demonstrationen gjorde med `Include()`.

Vi repeterade även hur vi kan ange fasta kolumnbredder, automatiska bredder eller proportionella bredder med `*`, `2*` och så vidare.

### Redigering och sparande av data

En DataGrid har som standard stöd för att redigera befintliga objekt samt, när datakällan tillåter det, lägga till och ta bort objekt.

När vi redigerar information direkt i en DataGrid arbetar vi med de C#-objekt som komponenten är kopplad till.

**En ändring i användargränssnittet är inte automatiskt en ändring i databasen.**

För att förändringarna ska sparas i databasen behöver EF Core känna till dem och vi behöver anropa `SaveChanges()`.

Vi behöver alltså fortfarande själva hantera hur och när förändringar ska sparas.

Det är inte heller nödvändigt att låta användaren redigera information direkt i tabellen. Vi kan exempelvis använda separata formulär och knappar för att lägga till, ändra och ta bort objekt.

Med `IsReadOnly="True"` kan vi förhindra direkt redigering i komponenten utan att förhindra att vi förändrar den bakomliggande samlingen programmatiskt.

### Konfiguration av DataGrid

Vi tittade på ett antal vanliga Properties för att konfigurera komponentens beteende och utseende.

#### Redigering och interaktion

| Property | Funktion |
| --- | --- |
| `AutoGenerateColumns` | Generera kolumner automatiskt. |
| `IsReadOnly` | Förhindra direkt redigering. |
| `CanUserAddRows` | Tillåta användaren att lägga till rader. |
| `CanUserDeleteRows` | Tillåta användaren att ta bort rader. |
| `CanUserReorderColumns` | Tillåta användaren att flytta kolumner. |
| `CanUserResizeColumns` | Tillåta ändring av kolumnbredd. |
| `CanUserResizeRows` | Tillåta ändring av radhöjd. |
| `CanUserSortColumns` | Tillåta sortering genom kolumnrubrikerna. |

#### Markering

Med `SelectionMode` kan vi välja om användaren ska kunna markera ett eller flera objekt:

- `Single`
- `Extended`

Med `SelectionUnit` kan vi välja vad som markeras:

- `FullRow`
- `Cell`
- `CellOrRowHeader`

Vi demonstrerade även hur användaren kan använda Ctrl och Shift för att markera flera objekt.

#### Utseende

Vi tittade bland annat på:

- `HorizontalScrollBarVisibility` och `VerticalScrollBarVisibility`
- `RowHeaderWidth`
- `AlternationCount`
- `RowBackground` och `AlternatingRowBackground`
- `GridLinesVisibility`

Genom att exempelvis använda olika bakgrundsfärger på varannan rad kan vi göra större tabeller mer lättlästa.

Det finns betydligt fler konfigurationsmöjligheter än de vi gick igenom idag. Se dokumentationen och dagens code-along för exempel.

## List och ObservableCollection

Vi repeterade skillnaden mellan en vanlig `List<T>` och en `ObservableCollection<T>` i samband med WPF.

En vanlig lista kan användas för att presentera en samling objekt, men meddelar inte automatiskt användargränssnittet när vi lägger till eller tar bort objekt programmatiskt.

En `ObservableCollection<T>` skickar notifieringar när innehållet i samlingen förändras, vilket gör att WPF kan uppdatera presentationen.

Eftersom `ToList()` i EF Core returnerar en vanlig lista kan vi använda denna lista för att skapa en ObservableCollection, som vi sedan tilldelar komponentens `ItemsSource`.

Kom ihåg att skilja på tre olika saker:

- Förändringar i själva samlingen.
- Förändringar av Properties på objekten i samlingen.
- Förändringar av informationen i databasen.

ObservableCollection hanterar notifieringar om förändringar i själva samlingen. För notifieringar om förändringar av objektens Properties använder vi normalt `INotifyPropertyChanged`, som vi tidigare arbetat med i C#-kursen.

Ingen av dessa mekanismer innebär i sig att förändringarna sparas i databasen.

## TreeView

En TreeView presenterar information i en hierarkisk struktur där varje nod kan innehålla underliggande noder.

Vi känner igen denna typ av komponent från exempelvis Solution Explorer i Visual Studio.

I vår demonstration ville vi representera relationerna i musikdatabasen som ett träd:

- Artist
  - Album
    - Track

Det intressanta i detta exempel är att noderna på olika nivåer i trädet representeras av objekt av olika datatyper.

Vi började med att hämta alla artister från databasen och tilldela dem till komponentens `ItemsSource`.

### DisplayMemberPath

Precis som med exempelvis ListBox och ComboBox kan vi använda `DisplayMemberPath` för att ange vilken Property på objekten som ska visas.

Genom att ange `Name` kunde vi visa artisternas namn istället för namnet på deras datatyp.

Detta är en enkel lösning när vi endast vill visa värdet från en specifik Property.

När vi vill ha olika presentationer för olika typer av noder, eller kombinera flera Properties i presentationen, behöver vi däremot en mer flexibel lösning.

### HierarchicalDataTemplate

Vi återkom till konceptet Data Templates från C#-kursen.

En Data Template beskriver hur ett dataobjekt ska presenteras i användargränssnittet.

En `HierarchicalDataTemplate` gör det dessutom möjligt att beskriva vilka objekt som ska representeras som underliggande noder i ett träd.

Vi definierade våra templates i komponentens `TreeView.Resources`.

Genom att ange `DataType` på respektive template kunde vi beskriva hur olika typer av objekt skulle presenteras:

| Datatyp | Presentation | Underliggande noder |
| --- | --- | --- |
| Artist | Name | Albums |
| Album | Title | Tracks |
| Track | Name | Inga |

WPF väljer då automatiskt vilken template som ska användas utifrån datatypen på objektet som representeras av respektive nod.

För att kunna referera till våra entitetsklasser från XAML behövde vi även inkludera deras C#-namespace med `clr-namespace`.

Precis som med vanliga Data Templates kan innehållet bestå av flera olika WPF-komponenter. Vi är alltså inte begränsade till att visa en enkel textsträng.

### Binding och relaterad data

Genom att ange `ItemsSource` på en HierarchicalDataTemplate kan vi binda de underliggande noderna till en samling på det aktuella objektet.

För en Artist band vi exempelvis `ItemsSource` mot dess `Albums`-samling.

För ett Album kunde vi på motsvarande sätt binda mot dess `Tracks`-samling.

Här fick vi en naturlig koppling mellan våra Navigation Properties i EF Core och den hierarkiska presentationen i WPF.

Det är dock viktigt att skilja på att definiera en Binding och att faktiskt hämta informationen från databasen.

Om vi inte har laddat in några album i artisternas Albums-samlingar finns det inga album för vår TreeView att presentera.

En Binding hämtar inte i sig information från databasen.

Vi använde därför Eager Loading med `Include()` och `ThenInclude()` för att först demonstrera hela trädstrukturen med artister, album och låtar.

### TextBlock, Run och Binding Mode

Vi tittade även på hur vi kan kombinera flera värden i presentationen av en nod.

Vi ville visa artistens namn tillsammans med antalet album inom parentes.

Genom att dela upp ett TextBlock i flera `Run`-element kunde vi kombinera vanlig text med Data Binding mot olika Properties.

Vi stötte då på ett problem när vi försökte binda mot `Albums.Count`.

Eftersom `Count` är en skrivskyddad Property kan vi läsa dess värde, men inte tilldela den ett nytt värde.

Vi löste detta genom att uttryckligen ange `Mode=OneWay` på bindningen.

Vi repeterade därmed skillnaden mellan att läsa ett värde från en datakälla och att ha en dubbelriktad bindning som även försöker skriva tillbaka ett värde.

Kom också ihåg från onsdagens lektion att `Albums.Count` i detta fall räknar antalet album i den inlästa samlingen, inte nödvändigtvis det totala antalet album i databasen.

## Kombinera TreeView och DataGrid

I slutet av lektionen kombinerade vi de två komponenterna till ett gemensamt användargränssnitt.

Vi placerade en TreeView till vänster och en DataGrid till höger.

Istället för att visa låtarna som ytterligare en nivå i trädet ville vi nu visa låtarna i tabellen när användaren valde ett album.

Vi använde eventet `SelectedItemChanged` på vår TreeView.

Genom eventargumentets `NewValue` fick vi tillgång till det objekt som användaren hade valt.

Eftersom noderna kan representera objekt av olika datatyper använde vi Pattern Matching i C# för att kontrollera om det valda objektet var ett Album.

När användaren valde ett album anropade vi vår metod `LoadTracks()` med det valda Album-objektet som argument.

Metoden skapade en ny kontext, hämtade de låtar som tillhörde albumet och uppdaterade vår DataGrid genom att tilldela den en ny ObservableCollection.

Vi såg därmed hur ett val i användargränssnittet kan styra vilken information vi hämtar från databasen och presenterar i en annan komponent.

Detta är ett vanligt mönster i applikationer där användaren navigerar mellan olika objekt och vill se mer detaljerad information om det valda objektet.

## När ska vi hämta data?

Vi återkom till diskussionen från onsdagens lektion om när vi bör hämta relaterad data.

I den första versionen av vår TreeView hämtade vi alla artister, alla deras album och alla albumens låtar när applikationen startade.

Det fungerar förhållandevis bra med en liten databas, men innebär att vi hämtar en stor mängd information som användaren kanske aldrig kommer att titta på.

I den slutliga versionen hämtade vi istället:

- Alla artister och deras album när applikationen startade.
- Låtarna för ett specifikt album först när användaren valde det.

Vi diskuterade även hur vi skulle kunna ta detta ytterligare ett steg genom att hämta en artists album först när användaren expanderar artistens nod.

På så sätt skulle vi kunna fördela databasanropen över användarens interaktion med applikationen, istället för att göra en stor fråga vid uppstart.

Det finns en avvägning mellan att hämta information i förväg och att hämta den när den behövs.

Genom att hämta information i förväg slipper vi vissa senare databasanrop, men riskerar samtidigt att:

- Förlänga applikationens uppstartstid.
- Överföra onödigt mycket data över nätverket.
- Använda mer minne än nödvändigt.
- Skapa problem när datamängderna växer.

Att en lösning fungerar bra med den lilla databas vi använder under kursen betyder inte nödvändigtvis att den fungerar bra med en betydligt större databas.

**Låt användarens behov styra vilken information som hämtas och när den hämtas.**

## Koppling till laborationen

DataGrid och TreeView är två användbara komponenter när ni bygger era WPF-applikationer i labb 2.

En DataGrid kan exempelvis användas för att presentera böcker eller lagersaldon, medan en TreeView kan användas för att navigera mellan hierarkiskt strukturerad information.

Det finns inget krav på att använda någon av dessa komponenter i laborationen. Välj de komponenter som passar bäst för den applikation ni vill bygga.

Fundera särskilt på:

- Vilken information användaren behöver se.
- Hur informationen ska presenteras.
- När informationen behöver hämtas från databasen.
- Hur användarens interaktioner ska påverka vilken data som visas.
- När eventuella förändringar ska sparas i databasen.

Se dagens code-along för de fullständiga exemplen i XAML och C#.
