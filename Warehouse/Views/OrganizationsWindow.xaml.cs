using System.Windows;
using Warehouse.ViewModels;
using WarehouseData.Models;

namespace Warehouse.Views
{
    public partial class OrganizationsWindow : Window
    {
        public OrganizationsWindow()
        {
            InitializeComponent();
            var vm = new OrganizationsViewModel();
            vm.OpenRequested += OnOpen;
            DataContext = vm;
        }

        void OnOpen(Organization org)
        {
            AppData.CurOrg = org;
            new MainWindow().Show();
            Close();
        }
    }
}
