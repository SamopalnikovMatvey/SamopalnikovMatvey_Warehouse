using System.Windows;
using Warehouse.ViewModels;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class ProductEditWindow : Window
    {
        public ProductEditWindow(Product p, bool isNew)
        {
            InitializeComponent();
            var vm = new ProductEditViewModel(p, isNew);
            vm.RequestClose += ok => { DialogResult = ok; };
            DataContext = vm;
        }
    }
}
