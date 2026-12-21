/*
SELECT name, compatibility_level
FROM sys.databases
WHERE [name] = 'master';

ALTER DATABASE everyloop
SET COMPATIBILITY_LEVEL = 170;
*/

-- Table-values functions, är funktioner som returnerar tabell-data. Man kan alltså göra "select from tablevaluedfunction".
--select * from generate_series(1, 20)
--select * from string_split('Table-values functions, är funktioner som returnerar tabell-data.', ' ');

declare @json json = '
  {
    "Id": 10248,
    "Customer": "VINET",
    "EmployeeId": 5,
    "Timestamps": {
      "OrderDate": "2012-07-04",
      "RequiredDate": "2012-08-01",
      "ShippedDate": "2012-07-16"
    },
    "ShipVia": 3,
    "Freight": 1.675000000000000e+001,
    "ShipInfo": {
      "Name": "Vins et alcools Chevalier",
      "Address": "59 rue de l''Abbaye",
      "City": "Reims",
      "Region": "Western Europe",
      "PostalCode": "51100",
      "Country": "France"
    },
    "Rows": [
      {
        "ProductName": "Queso Cabrales",
        "Supplier": {
          "Name": "Cooperativa de Quesos ''Las Cabras''",
          "City": "Oviedo",
          "Country": "Spain"
        },
        "Price": 1.400000000000000e+001,
        "Discount": 0.000000000000000e+000,
        "Quantity": 12
      },
      {
        "ProductName": "Singaporean Hokkien Fried Mee",
        "Supplier": {
          "Name": "Leka Trading",
          "City": "Singapore",
          "Country": "Singapore"
        },
        "Price": 9.800000000000001e+000,
        "Discount": 0.000000000000000e+000,
        "Quantity": 10
      },
      {
        "ProductName": "Mozzarella di Giovanni",
        "Supplier": {
          "Name": "Formaggi Fortini s.r.l.",
          "City": "Ravenna",
          "Country": "Italy"
        },
        "Price": 3.480000000000000e+001,
        "Discount": 0.000000000000000e+000,
        "Quantity": 5
      }
    ]
  }';

select * from openjson(@json);

select * from openjson(@json) with
(
  Id int,
  Customer nvarchar(10),
  [OrderDate] datetime2 '$.Timestamps.OrderDate',
  [ShipCountry] nvarchar(50) '$.ShipInfo.Country',
  [FirstProduct] nvarchar(50) '$.Rows[1].ProductName'
);








