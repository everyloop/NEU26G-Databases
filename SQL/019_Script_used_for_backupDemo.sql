
--create table demoData
--(
--	[id] int primary key identity(1, 1),
--	[data] uniqueidentifier default(newid()),
--	[timestamp] datetime2 default(sysdatetime())
--)

--truncate table demoData;

insert into demoData(data)
select newid() from generate_series(1, 5000, 1);

select count(*) from demoData;

select top 10 * from demoData order by id desc;

select sysdatetime();

insert into demoData(data) default values;

declare @newdata uniqueidentifier = newid();

update demoData set [data] = @newdata; 




