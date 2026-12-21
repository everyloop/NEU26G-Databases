
-- JSON_OBJECT:	Constructs JSON object text from zero or more expressions.
-- JSON_ARRAY:	Constructs JSON array text from zero or more expressions.

select json_array(4, 78, 45, 19, 'hello')
select json_object('name':'anders','age':45)

-- Vi kan kombinera JSON_OBJECT och JSON_ARRAY för att bygga godtycklig json-data.
-- (Det går även att skriva som en statisk sträng med json, men fördelen med dessa är att den automatiskt
--  lägger till escape sequences för tecken som behöver det. Bra om vi hämtar in externt data som kan
--  innehålla konstiga tecken. Se värdet Red i Colors nedan.)

declare @json json = json_object(
	'FirstName': 'Anders',
	'LastName': 'Andersson',
	'Contacts': json_object(
		'Email': 'anders@gmail.com',
		'Phone': '0702324678634'
	),
	'Colors': json_array('R[e"d', 'Blue', 'Yellow')
);

select @json

-- JSON_VALUE	Extracts a scalar value from a JSON string. Example:

select 
	json_value(@json, '$.FirstName') as 'Name',
	json_value(@json, '$.Contacts.Email') as 'Email',
	json_value(@json, '$.Colors[last]') as 'LastColor';

-- ISJSON:	Tests whether a string contains valid JSON.
select isjson(@json);

-- JSON_ARRAYAGG:	Constructs a JSON array from an aggregation of SQL data or columns.
select json_arrayagg(symbol) from Elements where period = 2;

-- JSON_OBJECTAGG:	Constructs a JSON object from an aggregation of SQL data or columns.
select cast(json_objectagg([symbol]:[name]) as json) from Elements where period = 2;


