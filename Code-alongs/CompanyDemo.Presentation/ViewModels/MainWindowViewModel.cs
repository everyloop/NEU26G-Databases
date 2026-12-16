using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CompanyDemo.Domain;
using System.Text;
using CompanyDemo.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;
using CompanyDemo.Presentation.Command;

namespace CompanyDemo.Presentation.ViewModels;

internal class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<OrderSummary> Orders { get; set; } = new ObservableCollection<OrderSummary>();

    public ObservableCollection<string> Regions { get; set; } = new ObservableCollection<string>();

    public string SelectedRegion
    {
        get { return field; }
        set
        {
            field = value;
            RaisePropertyChanged();
            LoadOrders(SelectedRegion);
            RaisePropertyChanged("Orders");
        }
    } = string.Empty;

    public OrderSummary? SelectedOrder
    {
        get { return field; }
        set
        {
            field = value;
            RaisePropertyChanged();
            ShowOrderDetailsCommand.RaiseCanExecuteChanged();
        }
    }

    public RelayCommand ShowOrderDetailsCommand { get; }

    public Action? ShowOrderDetails { get; set; }

    public MainWindowViewModel()
    {
        LoadRegions();

        ShowOrderDetailsCommand = new RelayCommand(obj => ShowOrderDetails(), CanShowOrderDetails);
    }

    private bool CanShowOrderDetails(object? arg) => SelectedOrder is not null;

    private void LoadRegions()
    {
        using var db = new CompanyContext();

        var regions = db.Orders.Select(o => o.ShipRegion ?? string.Empty).Distinct().ToList();

        Regions = new ObservableCollection<string>(regions);

        SelectedRegion = Regions.First();
    }

    private void LoadOrders(string region)
    {
        using var db = new CompanyContext();

        var orders = db.Orders
            .Where(o => o.ShipRegion == region)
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