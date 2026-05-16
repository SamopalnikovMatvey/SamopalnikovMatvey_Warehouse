using System.Windows;
using Warehouse.ViewModels;

namespace Warehouse.Views
{
    public partial class InvoicesListWindow : Window
    {
        public InvoicesListWindow()
        {
            InitializeComponent();
            var vm = new InvoicesListViewModel();
            vm.RequestClose += Close;
            DataContext = vm;
        }
    }
}
