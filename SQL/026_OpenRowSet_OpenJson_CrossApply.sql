
-- Övningsuppgift:
-- Skapa en tom databas, och läs in IronMaiden.json
-- Vi vill ha två tabeller i databasen:
-- 1: Albums, med Id och Titel
-- 2: Tracks, med alla tracks och kopplingar till AlbumId


declare @json json = (select * from openrowset(bulk 'c:\demodata\orderdemodata.json', single_clob) as import);

select
	Id,
	Customer,
	ProductName
from openjson(@json) with
(
  Id int,
  Customer nvarchar(10),
  [OrderDate] datetime2 '$.Timestamps.OrderDate',
  [ShipCountry] nvarchar(50) '$.ShipInfo.Country',
  [Rows] json '$.Rows' as json
) o
cross apply openjson(o.Rows) with
(
	ProductName nvarchar(50)
) r;
