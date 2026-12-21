
-- Övningsuppgift:
-- Skapa en tom databas, och läs in IronMaiden.json
-- Vi vill ha två tabeller i databasen:
-- 1: Albums, med Id och Titel
-- 2: Tracks, med alla tracks och kopplingar till AlbumId

-- Skapa databasen
create database IronMaiden

-- Sätt aktiv databas
use IronMaiden;

-- Läs in IronMaiden.json, spara innehållet i variablen @json
declare @json json = (select * from openrowset(bulk 'c:\DemoData\IronMaiden.json', single_clob) as import);


-- Skapa Albums
select *
into Albums
from openjson(@json) with
(
  Id int,
  Title nvarchar(100) '$.Album'
);


-- Skapa Tracks
select
	identity(int, 1, 1) as 'Id',
	Id as 'AlbumId',
	Title,
	Genre,
	Bytes,
	Milliseconds,
	MediaType
into 
	Tracks
from openjson(@json) with
(
  Id int,
  [Tracks] json as json
) a
cross apply openjson(a.Tracks) with
(
	Title nvarchar(100),
	Genre nvarchar(100),
	Bytes int '$.MetaData.Bytes',
	Milliseconds int '$.MetaData.Milliseconds',
	MediaType nvarchar(100) '$.MetaData.MediaType'
) t;



select * from Albums;
select * from Tracks;


-- Skapa Genres
select
	Identity(int, 1, 1) as 'Id',
	Genre as 'Name'
into
	Genres
from
(
	select distinct Genre from tracks
) subquery


-- Join på Genre-namn
select 
	* 
from 
	Tracks t
	join Genres g on g.Name = t.Genre


-- Uppdatera tracks, byt genrenamn mot genreid 
update t 
	set t.Genre = g.Id 
from
	Tracks t 
	join Genres g on g.Name = t.Genre

select * from tracks;


-- Byt datatyp: nvarchar -> int
ALTER TABLE Tracks
ALTER COLUMN Genre INT;


-- Byt namn: Genre -> GenreId
EXEC sp_rename 'Tracks.Genre', 'GenreId', 'COLUMN';


-- Slutresultat, tre tabeller:
select * from albums;
select * from tracks;
select * from genres;



-- Testa med join mellan tabellerna:
select
	a.title as 'Album',
	t.title as 'Track',
	g.Name as 'Genre'
from
	tracks t
	join albums a on a.Id = t.AlbumId
	join genres g on g.Id = t.GenreId

