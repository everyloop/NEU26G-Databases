# December 4

**Code-alongs:**  
[021_IndexDemo.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/021_IndexDemo.sql)  
[022_B+-tree.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/022_B%2B-tree.sql)  

## Lärandemål - Index i SQL Server

Efter lektionen ska du kunna:

- Förklara varför vi använder index i en databas.
- Förklara skillnaden mellan heap, clustered index och nonclustered index.
- Förstå den grundläggande strukturen hos ett B+-träd.
- Förklara Scan, Seek, Key Lookup och RID Lookup.
- Förstå hur `INCLUDE` och covering indexes fungerar.
- Läsa och tolka en enkel execution plan.
- Resonera kring när ett index är användbart och hur SQL-frågor påverkar indexanvändningen.

## 1. Varför använder vi index?

När en tabell innehåller stora mängder data kan det vara kostsamt att leta efter specifika rader. Utan en lämplig sökstruktur kan SQL Server behöva undersöka hela tabellen, även om vi bara vill hitta en enda rad.

Ett index är en datastruktur som gör det möjligt att komma åt data effektivare. Tänk på registret längst bak i en bok: istället för att läsa hela boken kan vi hitta rätt ämne och gå till rätt sida.

Index kan bland annat hjälpa vid:

- `WHERE` – filtrering.
- `JOIN` – matchning mellan tabeller.
- `ORDER BY` – sortering.
- `GROUP BY` – gruppering.

Index innebär dock en kostnad. De tar plats och behöver uppdateras när data förändras.

## 2. Hur lagras data?

SQL Server lagrar data i **pages** (datasidor). En page är 8 KB och kan innehålla flera rader.

När SQL Server behöver läsa data arbetar den med dessa sidor. Ju färre sidor som behöver läsas, desto mindre arbete krävs normalt.

### Heap

En heap är en tabell som saknar clustered index. Dataraderna har ingen definierad indexnyckelordning.

```sql
create table DemoData (
    a int,
    b int,
    c int
);
```

Om det inte finns något lämpligt nonclustered index behöver SQL Server normalt läsa igenom tabellen för att hitta matchande rader.

En heap kan ha både primary key och nonclustered index.

## 3. B+-träd

Vanliga clustered och nonclustered rowstore-index i SQL Server är organiserade som B+-träd.

Ett B+-träd är en balanserad sökstruktur där varje nod kan ha många barn. Till skillnad från ett binärt sökträd är antalet barn inte begränsat till två.

Trädet består av:

- **Root level** – trädets rot.
- **Intermediate levels** – noll eller flera mellanliggande nivåer.
- **Leaf level** – den nedersta nivån, där indexets dataposter finns.

Varje nod motsvarar en page. Sidorna ovanför lövnivån innehåller nyckelinformation och pekare till sidor på nästa nivå.

```text
                  Root page
           [ -∞ | 250 | 500 | 750 ]
              /     |     |     \
             v      v     v      v
          [1–249][250–499][500–749][750–999]
              <---- länkade leaf pages ---->
```

*Förenklat exempel med två nivåer och fyra lövsidor.*

Vid en sökning efter 620 kan SQL Server läsa root-pagen och sedan gå direkt till rätt leaf page.

Alla löv ligger på samma djup. Det betyder inte att de måste ligga direkt under root. Ett större index kan ha flera intermediate levels. Ett mycket litet index kan bestå av en enda page.

Eftersom varje page kan innehålla många pekare blir trädet normalt brett och grunt. En enkel sökning efter en unik nyckel kan därför kräva endast ett fåtal sidläsningar, även i en tabell med miljontals rader.

Lövsidorna är länkade, vilket gör intervallsökningar effektiva. SQL Server kan hitta början på intervallet och sedan fortsätta längs lövnivån.

## 4. Clustered index

Ett clustered index organiserar själva tabelldatan efter en eller flera indexnyckelkolumner.

På lövnivån finns de fullständiga dataraderna. Det klustrade indexet är alltså inte en separat kopia av tabellen – dess lövnivå är själva tabelldatan.

```sql
create table DemoData_pk (
    a int primary key clustered,
    b int,
    c int
);
```

En tabell kan bara ha ett clustered index eftersom tabelldatan bara kan vara organiserad i en sådan struktur åt gången.

Indexordningen är logisk; sidorna behöver inte ligga fysiskt intill varandra. En SQL-fråga garanterar inte heller någon resultatordning utan `ORDER BY`.

### Primary key vs clustered index

| Primary key | Clustered index |
| --- | --- |
| Logisk constraint | Lagrings- och indexstruktur |
| Måste vara unik | Behöver inte vara unik |
| Tillåter inte NULL | Kan tillåta NULL |
| Identifierar en rad | Organiserar tabelldatan |

I SQL Server skapas normalt ett unikt clustered index för en primary key om inget annat anges och tabellen inte redan har ett clustered index.

Det går att skilja på dessa koncept:

```sql
create table Example (
    Id int primary key nonclustered,
    Name nvarchar(100)
);

create clustered index IX_Example_Name
on Example(Name);
```

### Val av clustered index-nyckel

En bra generell utgångspunkt är en nyckel som är:

- Smal – tar lite lagringsutrymme.
- Unik – identifierar rader entydigt.
- Oföränderlig – behöver sällan eller aldrig uppdateras.
- Stigande – nya rader hamnar normalt i slutet av indexet.

En `int identity(1,1)` som primary key uppfyller normalt dessa egenskaper.

Slumpmässiga GUID-värden är ofta mindre lämpliga som clustered index-nyckel. De är större (16 bytes jämfört med 4 bytes för `int`) och nya värden kan hamna mitt i indexet, vilket medför extra arbete vid insättning.

## 5. Nonclustered index

Ett nonclustered index är en separat sökstruktur som organiseras efter en eller flera valda kolumner. En tabell kan ha flera nonclustered index.

```sql
create nonclustered index IX_DemoData_B
on DemoData_pk(b);
```

På lövnivån finns indexnyckeln och en **row locator**, som gör det möjligt att hitta den ursprungliga dataraden.

| Tabellstruktur | Row locator |
| --- | --- |
| Heap | RID (Row Identifier): fil, page och radplats |
| Clustered index | Clustered index-nyckeln (vid behov med intern uniquifier) |

Observera att det är clustered index-nyckeln, inte nödvändigtvis primary key, som används som row locator.

I vårt exempel innehåller nonclustered index på `b` därför även `a`.

```text
Nonclustered index (b)       Clustered index (a)

    b       a                   a      b      c
  100      901                 701    300     1
  200      801  ------------>  801    200     1
  300      701                 901    100     1
```

*Principen är att b används för sökning och a för att hitta den ursprungliga raden. Pekarna i ett nonclustered index på en clustered table är logiska nycklar, inte fysiska adresser.*

## 6. Scan och Seek

### Scan

SQL Server läser igenom en tabell eller ett index och undersöker de rader som behövs. En scan kan behöva läsa hela strukturen, men behöver inte alltid göra det.

- **Table Scan** – läser en heap.
- **Clustered Index Scan** – läser det klustrade indexet.
- **Index Scan** – läser ett nonclustered index.

En Index Scan kan vara billigare än en Clustered Index Scan eftersom ett nonclustered index ofta innehåller färre kolumner och därmed färre pages.

### Seek

SQL Server använder indexnyckeln för att navigera genom B+-trädet till ett värde eller början av ett intervall.

- **Clustered Index Seek** – söker i det klustrade indexet.
- **Index Seek** – söker i ett nonclustered index.

```sql
select * from DemoData_pk where a = 435634;
```

Ett index på `a` gör inte automatiskt en sökning på `b` effektivare.

## 7. Key Lookup och RID Lookup

Om SQL Server använder ett nonclustered index men behöver ytterligare kolumner kan den behöva hämta dessa från den ursprungliga dataraden.

- **Key Lookup** – hämtar data från clustered index med hjälp av dess nyckel.
- **RID Lookup** – hämtar data från en heap med hjälp av radens RID.

Anta ett clustered index på `a` och ett nonclustered index på `b`:

```sql
select a, b from DemoData_pk where b = 435634;
select a, b, c from DemoData_pk where b = 435634;
```

Den första frågan kan besvaras direkt från nonclustered index. Den andra kan behöva en Key Lookup för att hämta `c`.

En lookup utförs normalt för varje matchande rad när planen använder Nested Loops. Många lookups kan därför bli kostsamma.

## 8. INCLUDE och covering index

Vi kan lägga till ytterligare kolumner på lövnivån i ett nonclustered index med `INCLUDE`.

```sql
create nonclustered index IX_DemoData_B_includeC
on DemoData_pk(b)
include (c);
```

Nu finns `b` (indexnyckel), `a` (row locator) och `c` (included column) tillgängliga i indexet.

```sql
select a, b, c from DemoData_pk where b = 435634;
```

Frågan kan nu besvaras utan Key Lookup.

Ett **covering index** är ett index som innehåller all information en viss fråga behöver. Det är alltså en egenskap i förhållande till frågan, inte en separat indextyp.

Included columns används inte som söknycklar i B+-trädet. De gör ytterligare data tillgänglig på lövnivån.

Nackdelen är att indexet blir större och dyrare att underhålla.

## 9. Är Seek alltid bättre än Scan?

Nej. SQL Servers query optimizer försöker välja en plan med låg uppskattad kostnad.

Om ett nonclustered index hittar ett fåtal rader är Seek + Key Lookup ofta effektivt. Om det hittar många rader kan alla individuella lookups bli dyrare än att läsa hela tabellen.

Övergången brukar kallas **tipping point**. Det finns ingen fast gräns i procent som gäller alla tabeller och frågor.

Vilka kolumner frågan behöver spelar också roll. Om indexet täcker frågan försvinner kostnaden för lookups, vilket kan göra en Seek attraktiv även när många rader matchar.

**Selektivitet** handlar här om hur stor andel av tabellens rader ett sökvillkor matchar. Ett mycket selektivt villkor matchar få rader. Både antalet olika värden och deras fördelning är relevanta.

## 10. SARGability

SARGable står för *Search Argument Able*. Ett SARGable sökvillkor kan användas för att navigera i ett lämpligt index.

```sql
-- SARGable
select * from DemoData_pk where a = 500000;

-- Normalt inte SARGable
select * from DemoData_pk where a + 1 = 500001;

-- SARGable
select * from DemoData_pk where a = 500001 - 1;
```

En vanlig orsak till att ett villkor inte är SARGable är att vi applicerar en funktion eller beräkning på indexkolumnen.

Ett mer verklighetsnära exempel:

```sql
-- Normalt inte SARGable på OrderDate
where year(OrderDate) = 2026

-- SARGable
where OrderDate >= '20260101'
  and OrderDate < '20270101'
```

SARGability innebär att en seek är möjlig, inte att SQL Server garanterat väljer en seek. En fråga kan dessutom innehålla både SARGable och non-SARGable villkor.

## 11. Kostnaden för index

Index förbättrar ofta läsningar, men innebär också:

- Extra lagringsutrymme.
- Extra arbete vid INSERT, UPDATE och DELETE.
- Ytterligare strukturer som SQL Server behöver hålla uppdaterade.

SQL Server underhåller index automatiskt när data förändras. Index behöver inte byggas om för att innehålla aktuell data. Vid behov kan index organiseras om eller byggas om för att förbättra lagringsstrukturen.

Målet är inte att skapa så många index som möjligt, utan att hitta en bra balans mellan läsningar och skrivningar.

## 12. Hur undersöker vi indexanvändning?

### Actual Execution Plan

En execution plan visar vilka operationer SQL Server använder för att exekvera en fråga. En actual execution plan innehåller dessutom information från den faktiska körningen.

I SSMS: aktivera **Include Actual Execution Plan** med `Ctrl+M`.

Följ normalt dataflödet från höger till vänster. Operatorer kan arbeta tillsammans och behöver inte bli helt färdiga en i taget.

| Egenskap | Vad visar den? |
| --- | --- |
| Operator | Scan, Seek, Lookup etc. |
| Actual Number of Rows Read | Antal rader som undersöktes vid dataåtkomsten |
| Actual Number of Rows for All Executions | Antal rader operatorn skickade vidare totalt |
| Number of Executions | Antal gånger operatorn kördes |
| Output List | Kolumner som operatorn skickar vidare |
| Seek Predicates | Villkor som används för att navigera i indexet |
| Predicate | Villkor som används för ytterligare filtrering |

**Query cost (relative to the batch)** visar frågans uppskattade kostnad i förhållande till övriga frågor i samma batch. Det är inte uppmätt exekveringstid. Även kostnaderna i en actual execution plan är uppskattningar.

### STATISTICS IO

```sql
set statistics io on;
set statistics time off;
```

Resultatet visas under Messages i SSMS.

- **Logical reads** – antal sidåtkomster i buffer cache, även upprepade åtkomster till samma sida.
- **Physical reads** – antal sidor som lästes direkt från lagringen.
- **Read-ahead reads** – antal sidor som lästes in i förväg.

Logical reads är ett användbart mått när vi jämför hur mycket arbete olika frågor kräver. Exekveringstider är också viktiga, men varierar bland annat beroende på cache och belastning.

---

# Rast och praktisk demonstration

Under demon undersöker vi en tabell med en miljon rader och jämför:

1. Heap och clustered index.
2. Nonclustered index och vilka kolumner som finns tillgängliga.
3. Key Lookup, RID Lookup och INCLUDE.
4. Scan vs Seek och tipping point.
5. SARGable och non-SARGable sökvillkor.
6. B+-trädets faktiska struktur och logical reads.

---

# Sammanfattning och best practices

## Återkoppling efter demon

- Varför kan en sökning efter en enda rad kräva tusentals logical reads?
- Varför finns clustered index-nyckeln i ett nonclustered index?
- Varför behövs ibland en lookup och hur kan INCLUDE eliminera den?
- Varför kan samma WHERE-villkor ge olika execution plans beroende på vilka kolumner vi efterfrågar?
- Varför är en Scan ibland ett bättre val än en Seek?
- Hur kan sättet vi skriver ett sökvillkor påverka indexanvändningen?

## Best practices

- **Indexera utifrån applikationens faktiska frågor.** Tänk på vilka kolumner som används i WHERE, JOIN, ORDER BY och GROUP BY.
- **Välj en lämplig clustered index-nyckel.** Gärna smal, unik, oföränderlig och stigande.
- **Undvik onödiga SELECT *.** Hämta de kolumner applikationen behöver.
- **Använd INCLUDE vid behov.** Ett covering index kan eliminera kostsamma lookups, men gör inte indexet bredare än nödvändigt.
- **Skriv SARGable sökvillkor.** Undvik onödiga funktioner och beräkningar på indexerade kolumner.
- **Skapa inte index på allt.** Varje index har en kostnad i lagringsutrymme och skrivprestanda.
- **Utgå inte från att Seek alltid är bättre än Scan.** Hur många rader som matchar och vilka kolumner som behövs påverkar valet.
- **Mät istället för att gissa.** Använd execution plans, logical reads och vid behov exekveringstider.
- **Granska Missing Index-förslag kritiskt.** De är uppskattade förbättringsförslag, inte instruktioner att alltid skapa nya index.

> Målet med indexering är att göra applikationens databasåtkomst effektiv som helhet, inte att få varje enskild fråga att använda en Index Seek.

> Optimera inte bara för en enskild användares svarstid, utan även för systemets totala resursförbrukning och skalbarhet. En fråga som är tillräckligt snabb vid en enskild exekvering kan bli ett prestandaproblem när den exekveras tusentals gånger.
