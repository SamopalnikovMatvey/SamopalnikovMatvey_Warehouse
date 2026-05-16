using System.Windows;
using Warehouse.ViewModels;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class InvoiceWindow : Window
    {
        public InvoiceWindow(Invoice inv)
        {
            InitializeComponent();
            var vm = new InvoiceViewModel(inv);
            vm.RequestClose += () => Close();
            DataContext = vm;
        }
    }
}
