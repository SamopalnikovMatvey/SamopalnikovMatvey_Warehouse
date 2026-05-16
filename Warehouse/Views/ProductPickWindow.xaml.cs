using System.Collections.Generic;
using System.Windows;
using Warehouse.ViewModels;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class ProductPickWindow : Window
    {
        public ProductPickViewModel Vm { get; private set; }

        public ProductPickWindow(List<Product> items)
        {
            InitializeComponent();
            Vm = new ProductPickViewModel(items);
            Vm.RequestClose += ok => { DialogResult = ok; };
            DataContext = Vm;
        }
    }
}
