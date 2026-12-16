using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CompanyDemo.Domain;
using System.Text;
using CompanyDemo.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

namespace CompanyDemo.Presentation.ViewModels;

internal class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<OrderSummary> Orders { get; set; }

    public MainWindowViewModel()
    {
        LoadOrders();    
    }

    private void LoadOrders()
    {
        using var db = new CompanyContext();

        var orders = db.Orders
            .Include(o => o.Customer)
            .Select(o => new OrderSummary()
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                CustomerName = o.Customer!.CompanyName ?? string.Empty,
                City = o.ShipCity ?? string.Empty,
                Country = o.ShipCountry ?? string.Empty,
                NumberOfRows = o.OrderDetails.Count(),
                TotalAmount = (decimal)(o.OrderDetails.Sum(o => o.UnitPrice * o.Quantity * (1 - o.Discount)) ?? 0.0)
            })
            .ToList();

        Orders = new ObservableCollection<OrderSummary>(orders);
    }
}

class OrderSummary
{
    public int Id { get; set; }

    public string? OrderDate { get; set; }

    public string CustomerName { get; set; }

    public string City { get; set; }

    public string Country { get; set; }

    public int NumberOfRows { get; set; }

    public decimal TotalAmount { get; set; }
}