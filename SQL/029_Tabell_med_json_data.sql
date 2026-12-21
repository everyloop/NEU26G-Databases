

create database jsonDemo

use jsonDemo;

drop table Products

create table Products
(	
	Id int primary key identity(1, 1),
	Name nvarchar(50),
	Details json
)

insert into Products values ('Keyboard A', '{"Layout":"SE", "NumberOfKeys": 108, "Color":"Black"}');
insert into Products values ('Keyboard B', '{"Layout":"US", "NumberOfKeys": 96, "Color":"White"}');
insert into Products values ('Keyboard C', '{"Layout":"US", "NumberOfKeys": 102}');
insert into Products values ('Phone A', '{"DisplaySize": 8.4}');
insert into Products values ('Phone B', '{"DisplaySize": 8.4, "Color":"Black"}');

-- Vi kan använda Json_value för att t.ex ta ut, filtrera eller gruppera på enskilda json-nycklar:

select Id, Name, Json_value(Details, '$.Color') as 'Color' from Products;

select Id, Name, Json_value(Details, '$.Color') from Products where Json_value(Details, '$.NumberOfKeys') > 100;


-- Vi kan även använda Json_modify för att uppdatera värden på enskilda nycklar:

update Products set Details = json_modify(details, '$.Color', 'Red') where Json_value(Details, '$.Color') = 'Black';
select * from Products;

