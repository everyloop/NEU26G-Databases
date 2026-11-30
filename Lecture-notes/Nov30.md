
# November 30

## Authentication – vem är det som ansluter?

Vi tittade på två olika sätt att autentisera sig mot SQL Server:

- **Windows Authentication** – använder användarens befintliga Windows-identitet.
- **SQL Server Authentication** – använder ett användarnamn och lösenord som hanteras av SQL Server.

För att tillåta båda behöver servern konfigureras för **SQL Server and Windows Authentication mode** (Mixed Mode). Efter att inställningen ändrats behöver SQL Server-tjänsten startas om.

Vi pratade även om den inbyggda administratörsinloggningen `sa` (System Administrator). Av säkerhetsskäl är det ofta lämpligt att låta denna vara inaktiverad, eftersom det är ett välkänt användarnamn som kan utsättas för exempelvis brute-force-attacker.

## Logins och Users

I SQL Server är det viktigt att skilja på två olika nivåer:

- **Login** – en identitet på servernivå som används för att ansluta till SQL Server.
- **User** – en identitet i en specifik databas som används för att hantera rättigheter inom den databasen.

Genom **User Mapping** kopplar vi en Login till en User i en databas. Samma Login kan vara kopplad till användare i flera olika databaser, med olika rättigheter i respektive databas.

Att kunna logga in på servern innebär alltså inte automatiskt att man har tillgång till alla databaser på servern.

I SSMS hittar vi Logins under Security på servernivå, medan Users finns under Security i respektive databas.

## Roles (roller)

Istället för att tilldela varje användare alla rättigheter individuellt kan vi använda roller. Det finns både fördefinierade roller och möjlighet att skapa egna.

På servernivå tittade vi framför allt på:

- `public` – en grundläggande roll som alla Logins tillhör.
- `sysadmin` – fullständiga rättigheter på hela SQL Server-instansen.

På databasnivå tittade vi bland annat på:

| Roll | Rättigheter |
| --- | --- |
| `db_owner` | Fullständiga rättigheter i databasen. |
| `db_datareader` | Läsa data från alla användartabeller och vyer. |
| `db_datawriter` | Lägga till, ändra och ta bort data i användartabeller. |
| `db_ddladmin` | Utföra DDL-kommandon som förändrar databasens struktur. |
| `db_denydatareader` | Förhindrar läsning av data i användartabeller och vyer. |
| `db_denydatawriter` | Förhindrar ändringar av data i användartabeller. |

En viktig säkerhetsprincip är **Principle of Least Privilege** – att en användare eller applikation inte ska ha fler rättigheter än vad som behövs för att utföra sina uppgifter.

En C#-applikation som använder en databas bör exempelvis normalt inte ansluta som `sysadmin`.

## Permissions – rättigheter på enskilda objekt

Utöver roller kan vi tilldela rättigheter på specifika databasobjekt, exempelvis tabeller, vyer och Stored Procedures.

- `GRANT` – tilldelar en rättighet.
- `DENY` – nekar uttryckligen en rättighet.
- `REVOKE` – tar bort en tidigare explicit tilldelning eller nekning av en rättighet.
- `WITH GRANT OPTION` – ger även mottagaren möjlighet att tilldela rättigheten vidare till andra.

Som huvudregel har `DENY` företräde framför `GRANT`. Vi kan därför exempelvis ge en användare rollen `db_datareader`, men uttryckligen neka läsning från en viss tabell.

Vilka rättigheter som finns beror på typen av objekt. På en tabell kan vi exempelvis tilldela `SELECT`, `INSERT`, `UPDATE` och `DELETE`, medan vi på en Stored Procedure kan tilldela `EXECUTE`.

Det går även att begränsa åtkomst på kolumnnivå, och genom andra mekanismer även på radnivå.

Vi demonstrerade hur rättigheter kan konfigureras både genom SSMS gränssnitt och med SQL-kod.

## Grundläggande nätverkskommunikation

Hittills har vi huvudsakligen kört både klienten (SSMS) och servern (SQL Server) på samma dator. Idag tittade vi på hur vi kan ansluta till en SQL Server som körs på en annan dator över ett nätverk.

### TCP/IP

**TCP/IP** är en samling protokoll för nätverkskommunikation. Protokollen gör att olika enheter är överens om hur kommunikationen ska gå till och utgör grunden för kommunikationen på internet.

Andra protokoll, exempelvis HTTP, bygger vidare på denna grundläggande nätverkskommunikation.

### IP-adresser

En **IP-adress** används för att adressera en enhet i ett nätverk.

Det finns två versioner som är bra att känna igen:

- **IPv4** – 32-bitars adresser, exempelvis `192.168.212.218`. Används fortfarande i stor utsträckning, men antalet möjliga adresser är begränsat.
- **IPv6** – 128-bitars adresser, exempelvis `2001:0db8:85a3:0000:0000:8a2e:0370:7334`. Har ett betydligt större adressutrymme.

IPv4-adressen `127.0.0.1` är en speciell adress (loopback) som alltid pekar tillbaka till den egna datorn.

Med kommandot `ipconfig` i PowerShell kan vi se vilka IP-adresser vår dator har.

### Portnummer

IP-adressen används för att nå rätt enhet, medan **portnumret** används för att nå rätt tjänst på enheten.

En dator kan exempelvis köra både en webbserver och en databasserver samtidigt. Dessa kan då lyssna på olika portar.

SQL Server använder vanligtvis TCP-port `1433` för en standardinstans, men detta går att konfigurera.

### Domännamn och DNS

Ett **domännamn** är ett läsbart namn som kan användas istället för en IP-adress, exempelvis `google.com`. Ändelser som `.com`, `.se` och `.org` kallas toppdomäner.

**DNS (Domain Name System)** är ett distribuerat system som bland annat används för att slå upp vilka IP-adresser ett domännamn motsvarar. Vi kan jämföra det med en telefonbok.

`localhost` är ett speciellt värdnamn som pekar tillbaka till den egna datorn, vanligtvis via `127.0.0.1` eller motsvarande IPv6-adress.

## Lokala och publika IP-adresser

IP-adresser som börjar med `192.168.` är exempel på privata IP-adresser som används i lokala nätverk.

Samma privata IP-adress kan därför förekomma i många olika nätverk utan att det uppstår någon konflikt.

Flera datorer i ett lokalt nätverk kan dela på en publik IP-adress när de kommunicerar över internet. Routern håller då reda på vilken dator trafiken hör till och skickar tillbaka svaren till rätt enhet. Detta är ett exempel på **NAT (Network Address Translation)**.

Det är därför en student som sitter hemma inte kan ansluta direkt till en privat IP-adress på skolans nätverk.

Vi pratade även kort om **Port Forwarding**, som innebär att en router vidarebefordrar inkommande trafik på en viss port till en enhet i det lokala nätverket.

## Konfigurera SQL Server för nätverksanslutningar

För att kunna ansluta till varandras SQL Server-instanser över det lokala nätverket gjorde vi följande:

1. Aktiverade TCP/IP för aktuell instans i SQL Server Configuration Manager.
2. Kontrollerade vilket TCP-portnummer instansen använder.
3. Startade om SQL Server-tjänsten.
4. Skapade en Inbound Rule i Windows Defender Firewall som tillåter inkommande TCP-trafik på den aktuella porten.
5. Kontrollerade datorns IP-adress med `ipconfig`.
6. Anslöt från en annan dator med SSMS, med serverns IP-adress och en giltig Login.

För våra övningar aktiverade vi även SQL Server Authentication och skapade användare med begränsade rättigheter.

Det är viktigt att skilja på nätverksåtkomst och databasrättigheter. Att kunna kommunicera med SQL Server över nätverket innebär inte att man automatiskt får logga in eller läsa data.

## Brandväggar och nätverkssäkerhet

En brandvägg kontrollerar vilken nätverkstrafik som tillåts till och från datorn.

Vi tittade på hur vi kan skapa regler som endast gäller för privata nätverk, så att vi inte i onödan exponerar vår SQL Server när vi exempelvis ansluter till ett publikt Wi-Fi på ett café eller en flygplats.

Vi tittade även på hur vi genom inställningen **Scope** kan begränsa en brandväggsregel till specifika IP-adresser (allowlisting, även kallat whitelisting).

**Undvik att stänga av brandväggen för att lösa anslutningsproblem.** Tillåt istället den trafik som faktiskt behövs.

## Flera SQL Server-instanser på samma dator

Det går att köra flera instanser av SQL Server på samma dator. Instanserna är separata databasservrar med egna databaser, användare och inställningar.

När flera instanser lyssnar på samma IP-adress behöver de använda olika TCP-portar.

Under demonstrationen konfigurerade vi två instanser att använda port `1433` respektive `1435`. Genom att ange IP-adress och portnummer kunde vi välja vilken instans vi ville ansluta till.

I SSMS anges portnumret efter ett kommatecken:

`192.168.212.218,1435`

Vi fick också ett praktiskt exempel på hur viktigt det är att kontrollera vilken serverinstans man faktiskt är ansluten till.

## Praktisk övning

Vi avslutade med att prova att ansluta till varandras SQL Server-instanser över nätverket och experimentera med olika användare, roller och rättigheter.

Testa gärna både operationer som användaren ska ha rätt att utföra och operationer som ska nekas.

Målet är att förstå hela kedjan: från nätverkskommunikation och anslutning till autentisering och behörigheter på enskilda databasobjekt.
