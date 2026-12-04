/*
create database IndexDemo;

use IndexDemo;

-- Heap
create table DemoData
(
	a int,
	b int,
	c int
)

insert into DemoData
select value, 1000001 - value, value % 10
from generate_series(1, 1000000);

select * from DemoData;

-- Clustered index
create table DemoData_pk
(
	a int primary key clustered,
	b int,
	c int
)

insert into DemoData_pk
select * from DemoData;


-- Include statistics
set nocount on
set statistics io on;

-- Logical reads = antal sidåtkomster (8 kB/page)

-- Ctrl+M: Include actual execution plan.
-- Execution plans visar hur SQL Server hämtar data.

select * from DemoData where a = 456372;
select * from DemoData_pk where a = 456372;
select * from DemoData_pk where b = 456372;


-- Clustered + nonclustered
create table DemoData_pk_indexB
(
	a int primary key clustered,
	b int,
	c int,
	index IX_DemoData_B nonclustered (b)
)

insert into DemoData_pk_indexB
select * from DemoData;

-- Clustered + nonclustered med INCLUDE
create table DemoData_pk_indexB_includeC
(
	a int primary key clustered,
	b int,
	c int,
	index IX_DemoData_B_includeC nonclustered (b) include (c)
)

insert into DemoData_pk_indexB_includeC
select * from DemoData;
*/

-- Vilka kolumner finns i ett nonclustered index?

select b from DemoData_pk_indexB where b = 456372;

select a, b from DemoData_pk_indexB where b = 456372;

select a, b, c from DemoData_pk_indexB where b = 456372;

select a, b, c from DemoData_pk_indexB_includeC where b = 456372;


-- Scan vs Seek

select a, b, c from DemoData_pk_indexB where b = 456372;

select a, b, c from DemoData_pk_indexB where b between 1 and 10;

select a, b, c from DemoData_pk_indexB where b between 1 and 1000;

select a, b, c from DemoData_pk_indexB where b between 1 and 10000;


-- SARGability

-- Den andra av dessa 3 queries är INTE sargable och använder därför en scan = mycket långsamare
select * from DemoData_pk where a = 500000;
select * from DemoData_pk where a + 1 = 500001;
select * from DemoData_pk where a = 500001 - 1;

-- Rimligare exempel (än vårt demodata) är t.ex
select .... where year(createAt) = 2009
select .... where lastname like 'b%'


-- RID lookup

-- Lägg till ett index på befintlig tabell
create nonclustered index IX_Heap_B on DemoData(b);

select c from DemoData where b = 456372;

-- Ta bort ett index från en tabell
drop index IX_Heap_B on DemoData;


