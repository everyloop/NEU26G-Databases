
# December 21

**Code-alongs:**  
[023_For_json_path.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/023_For_json_path.sql)  
[024_IronMaiden_for_json_example.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/024_IronMaiden_for_json_example.sql)  
[025_OpenJson.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/025_OpenJson.sql)  
[026_OpenRowSet_OpenJson_CrossApply.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/026_OpenRowSet_OpenJson_CrossApply.sql)  
[027_Omvandla_IronMaiden_json_till_normaliserade_tabeller.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/027_Omvandla_IronMaiden_json_till_normaliserade_tabeller.sql)  
[028_Json-funktioner.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/028_Json-funktioner.sql)  
[029_Tabell_med_json_data.sql](https://github.com/everyloop/NEU26G-Databases/blob/main/SQL/029_Tabell_med_json_data.sql)  

## Innehållsförteckning

- [JSON i SQL Server](#json-i-sql-server)
- [Från tabelldata till JSON](#från-tabelldata-till-json)
- [JSON Path Expressions](#json-path-expressions)
- [Från JSON till tabelldata](#från-json-till-tabelldata)
- [Importera JSON-filer](#importera-json-filer)
- [CROSS APPLY](#cross-apply)
- [Normalisera importerad data](#normalisera-importerad-data)
- [JSON-funktioner](#json-funktioner)
- [Lagra JSON i en relationsdatabas](#lagra-json-i-en-relationsdatabas)
- [Compatibility Level](#compatibility-level)
- [Sammanfattning](#sammanfattning)

---

## JSON i SQL Server

Vi byggde idag vidare på förra lektionens genomgång av olika typer av databaser.

SQL Server är i grunden en relationsdatabas, men har med tiden fått stöd för flera olika sätt att representera och hantera data. Detta är ett exempel på en **Multi-model Database**.

SQL Server fick stöd för JSON redan 2016, men då lagrades informationen fortfarande som text i exempelvis `nvarchar(max)`.

I SQL Server 2025 finns även en separat datatyp, `json`, som lagrar informationen i ett binärt format. Detta möjliggör effektivare lagring och bearbetning av JSON-data.

Under dagens lektion tittade vi på tre huvudsakliga användningsområden:

- Omvandla tabelldata till JSON.
- Omvandla JSON till tabelldata.
- Lagra och bearbeta JSON direkt i en relationsdatabas.

## Från tabelldata till JSON

En viktig skillnad mellan tabelldata och JSON är hur informationen struktureras.

Tabelldata har en platt struktur där alla rader har samma uppsättning kolumner. JSON kan istället representera information hierarkiskt, med objekt och arrayer inuti andra objekt.

En order kan exempelvis representeras som ett JSON-objekt som innehåller en array med samtliga orderrader.

I SQL Server kan vi generera JSON direkt från en SELECT-sats med hjälp av:

- `FOR JSON AUTO` – SQL Server bestämmer till stor del strukturen utifrån vår fråga, inklusive vilka tabeller vi hämtar information från.
- `FOR JSON PATH` – vi får större kontroll över hur resultatet ska struktureras.

Med `FOR JSON PATH` kan vi använda alias med punktnotation för att gruppera information i underliggande objekt, exempelvis `Timestamps.OrderDate` och `Timestamps.ShippedDate`.

För att skapa underliggande arrayer kan vi använda korrelerade subqueries som i sin tur genererar JSON.

Vi tittade även på några inställningar:

- `WITHOUT_ARRAY_WRAPPER` – tar bort den omslutande arrayen. Användbart när resultatet ska bestå av ett enda objekt.
- `INCLUDE_NULL_VALUES` – inkluderar även nycklar vars värden är NULL.
- `ROOT` – lägger till ett omslutande rotobjekt.

Detta är användbart när vi exempelvis behöver exportera information till ett annat system, en applikation eller ett API som förväntar sig en specifik JSON-struktur.

## JSON Path Expressions

För att referera till information på olika nivåer i en JSON-struktur kan vi använda JSON Path Expressions.

| Path | Betydelse |
| --- | --- |
| `$` | Roten av JSON-dokumentet. |
| `$.Customer` | Värdet för nyckeln Customer. |
| `$.ShipInfo.Country` | Country i objektet ShipInfo. |
| `$.Rows[0]` | Första elementet i arrayen Rows. |
| `$.Rows[0].ProductName` | Produktnamnet i första orderraden. |

Vi använder alltså punktnotation för att navigera mellan objekt och index för att komma åt element i arrayer.

Precis som i C# börjar indexeringen på 0.

Tänk även på att nycklarna är case-sensitive när vi arbetar med JSON Paths i SQL Server.

## Från JSON till tabelldata

För att göra det omvända använder vi funktionen `OPENJSON`.

Detta är en **Table-valued Function**, vilket innebär att den returnerar tabelldata istället för ett enskilt värde.

Andra exempel på Table-valued Functions som vi tidigare tittat på är `GENERATE_SERIES()` och `STRING_SPLIT()`.

I sin enklaste form returnerar `OPENJSON` tre kolumner:

- `key` – nyckeln eller elementets index.
- `value` – värdet.
- `type` – värdets JSON-datatyp.

Med hjälp av `WITH` kan vi istället själva definiera vilka kolumner vi vill få ut, vilka SQL-datatyper de ska ha och var i JSON-strukturen informationen finns.

På så sätt kan vi platta ut en hierarkisk JSON-struktur till vanlig tabelldata.

Med `AS JSON` kan vi även behålla ett underliggande objekt eller en array som JSON för att bearbeta informationen vidare i nästa steg.

## Importera JSON-filer

Med `OPENROWSET` tillsammans med `BULK` kan vi läsa in innehållet från en extern fil.

Vi använde `SINGLE_CLOB` för att läsa in hela filens innehåll som ett textvärde, som vi sedan kunde bearbeta med `OPENJSON`.

Kom ihåg att det är SQL Server som läser filen. Sökvägen behöver därför vara tillgänglig för servern, och det behöver finnas rättigheter att läsa filen.

Genom att kombinera `OPENROWSET` och `OPENJSON` kan vi alltså importera och bearbeta information från JSON-filer direkt i SQL Server, utan att behöva skriva en separat C#-applikation för detta.

## CROSS APPLY

När ett JSON-dokument innehåller flera objekt som i sin tur innehåller arrayer behöver vi kunna bearbeta varje underliggande array separat.

Vi introducerade därför `CROSS APPLY`.

Till skillnad från en vanlig JOIN kan vi med CROSS APPLY använda information från varje rad på vänster sida som input till ett tabelluttryck på höger sida.

I vårt exempel använde vi:

- `OPENJSON` för att få ut samtliga ordrar.
- `CROSS APPLY` tillsammans med ytterligare en `OPENJSON` för att få ut orderraderna för respektive order.

Resultatet blir en rad per orderrad, där vi även har tillgång till information från den tillhörande ordern.

Vi kan fortsätta på samma sätt med ytterligare CROSS APPLY om vi behöver bearbeta arrayer på ännu djupare nivåer.

## Normalisera importerad data

Som övning exporterade vi information om Iron Maidens album och låtar från Music-schemat i Everyloop-databasen till JSON.

Vi gjorde sedan det omvända och importerade informationen till en ny databas.

Vi skapade först två tabeller:

- Albums – en rad per album.
- Tracks – en rad per låt, med AlbumId som koppling till respektive album.

Vi passade även på att bryta ut genrer till en separat Genres-tabell för att minska redundansen.

Under genomgången repeterade vi flera tidigare SQL-koncept:

- `SELECT INTO` för att skapa en ny tabell utifrån resultatet av en fråga.
- `IDENTITY()` för att generera nya Id-värden tillsammans med SELECT INTO.
- `DISTINCT` för att få ut unika värden.
- Subqueries.
- UPDATE i kombination med JOIN.
- ALTER TABLE för att ändra en kolumns datatyp.
- `sp_rename` för att byta namn på en kolumn.

Vi kunde slutligen använda vanliga JOIN-operationer för att kombinera informationen från de tre tabellerna igen.

För att göra detta till en komplett relationsdatabas behöver vi även definiera Primary Keys, Foreign Keys och eventuella andra integritetsvillkor.

Övningen visar hur vi kan ta information från ett dokumentorienterat format och anpassa den till en relationsmodell.

## JSON-funktioner

SQL Server har ett antal inbyggda funktioner för att skapa, läsa, validera och modifiera JSON.

Vi tittade bland annat på följande:

| Funktion | Användningsområde |
| --- | --- |
| `ISJSON()` | Kontrollerar om informationen är giltig JSON. |
| `JSON_OBJECT()` | Skapar ett JSON-objekt. |
| `JSON_ARRAY()` | Skapar en JSON-array. |
| `JSON_VALUE()` | Hämtar ett enskilt skalärt värde. |
| `JSON_MODIFY()` | Returnerar JSON med ett modifierat värde. |
| `JSON_ARRAYAGG()` | Sammanställer värden från flera rader till en JSON-array. |
| `JSON_OBJECTAGG()` | Sammanställer nycklar och värden från flera rader till ett JSON-objekt. |

Vi kan kombinera JSON_OBJECT och JSON_ARRAY för att bygga mer komplexa JSON-strukturer.

En fördel med att använda dessa funktioner istället för att själva sätta ihop JSON som text är att de automatiskt hanterar tecken som behöver escape sequences.

Vi pratade även om begreppet **skalärt värde**, vilket innebär ett enskilt värde, till skillnad från exempelvis en array, ett objekt eller en tabell.

## Lagra JSON i en relationsdatabas

Vi avslutade med att titta på hur vi kan kombinera traditionell tabelldata med JSON.

Som exempel skapade vi en Products-tabell med en JSON-kolumn som heter Details.

Alla produkter har vissa gemensamma egenskaper, exempelvis Id och Name, men olika typer av produkter kan ha olika specifika egenskaper.

Ett tangentbord kan exempelvis ha:

- Layout
- NumberOfKeys
- Color

En mobiltelefon kan istället ha:

- DisplaySize
- Color

Genom att lagra dessa produktspecifika egenskaper i en JSON-kolumn behöver vi inte skapa en separat kolumn för varje tänkbar produktegenskap.

Med `JSON_VALUE()` kan vi fortfarande använda informationen i våra SELECT-, WHERE- och GROUP BY-uttryck.

Med `JSON_MODIFY()` kan vi även uppdatera enskilda egenskaper. Under demonstrationen ändrade vi exempelvis färgen på alla svarta produkter till röd.

När JSON lagras som vanlig text kan vi använda ISJSON tillsammans med en CHECK Constraint för att säkerställa att informationen har giltig JSON-syntax.

Med den nya datatypen `json` sker denna validering automatiskt.

Vi nämnde även det nyare stödet för JSON-index, som kan effektivisera sökningar i JSON-data.

### Flexibilitet kontra normalisering

Att vi har möjlighet att lagra JSON i en tabell betyder inte att vi alltid bör göra det.

Med traditionell tabelldata har vi goda möjligheter att definiera datatyper, relationer och integritetsvillkor för enskilda egenskaper.

JSON ger oss istället större flexibilitet när olika objekt behöver kunna innehålla olika typer av information.

Det handlar därför om att välja en lämplig representation utifrån vilken information vi hanterar och hur den ska användas.

## Compatibility Level

Under lektionen fick vi även ett exempel på att en funktion inte nödvändigtvis är tillgänglig bara för att vi använder en ny version av SQL Server.

Varje databas har en **Compatibility Level**, som bland annat påverkar vilken SQL-funktionalitet som är tillgänglig och hur vissa frågor bearbetas.

| SQL Server-version | Compatibility Level |
| --- | --- |
| 2017 | 140 |
| 2019 | 150 |
| 2022 | 160 |
| 2025 | 170 |

Vår Everyloop-databas hade en äldre Compatibility Level, vilket gjorde att GENERATE_SERIES inte var tillgänglig trots att servern körde en nyare version.

Vi tittade på hur vi kan kontrollera detta genom systemvyn `sys.databases` och ändra nivån med `ALTER DATABASE`.

## Sammanfattning

Det viktigaste från dagens lektion är förståelsen för att samma information kan representeras på flera olika sätt.

Vi har sett hur vi kan:

- Omvandla normaliserad tabelldata till hierarkisk JSON.
- Omvandla hierarkisk JSON till normaliserad tabelldata.
- Kombinera de båda representationerna i samma databas.

JSON är särskilt användbart när vi behöver utbyta information mellan olika system eller hantera information med varierande struktur.

Relationsmodellen är däremot ofta lämpligare när vi vill säkerställa dataintegritet, undvika redundans och hantera relationer mellan olika typer av information.

Ni behöver inte memorera syntaxen för alla JSON-funktioner vi tittade på idag. Det viktiga är att känna till vilka möjligheter som finns och kunna identifiera när de är användbara. När behovet uppstår kan ni alltid återvända till dagens kodexempel och dokumentationen.
