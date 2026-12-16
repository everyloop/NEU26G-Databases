using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CompanyDemo.Domain;
using System.Text;
using CompanyDemo.Infrastructure.Model;

namespace CompanyDemo.Presentation.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<Order> Orders { get; set; }

        public MainWindowViewModel()
        {
            LoadOrders();    
        }

        private void LoadOrders()
        {
            using var db = new CompanyContext();

            var orders = db.Orders.ToList();

            Orders = new ObservableCollection<Order>(orders);
        }
    }
}
