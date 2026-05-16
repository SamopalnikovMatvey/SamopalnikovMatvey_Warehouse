using System.Windows;
using Warehouse.ViewModels;

namespace Warehouse
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            if (AppData.CurOrg == null)
            {
                Close();
                return;
            }
            var vm = new MainViewModel();
            DataContext = vm;
            AppData.CurWh = vm.SelWh;
        }
    }
}
