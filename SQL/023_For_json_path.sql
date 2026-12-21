select top 5 
	Id,
	CustomerId as 'Customer',
	EmployeeId,
	OrderDate as 'Timestamps.OrderDate',
	RequiredDate as 'Timestamps.RequiredDate',
	ShippedDate as 'Timestamps.ShippedDate',
	ShipVia,
	Freight,
	ShipName as 'ShipInfo.Name',
	ShipAddress as 'ShipInfo.Address',
	ShipCity as 'ShipInfo.City',
	ShipRegion as 'ShipInfo.Region',
	ShipPostalCode as 'ShipInfo.PostalCode',
	ShipCountry as 'ShipInfo.Country',
	(
		select 
			p.ProductName,
			s.CompanyName as 'Supplier.Name',
			s.City as 'Supplier.City',
			s.Country as 'Supplier.Country',
			od.UnitPrice as 'Price',
			od.Discount,
			od.Quantity
		from 
			company.order_details od
			join company.products p on p.Id = od.ProductId
			join company.suppliers s on p.SupplierId = s.Id
		where 
			od.OrderId = o.Id 
		for json path
	) as 'Rows'
from 
	company.orders o
for json path
