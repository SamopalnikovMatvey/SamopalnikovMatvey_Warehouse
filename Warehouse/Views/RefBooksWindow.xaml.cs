using System.Windows;
using Warehouse.ViewModels;

namespace Warehouse.Views
{
    public partial class RefBooksWindow : Window
    {
        public RefBooksWindow()
        {
            InitializeComponent();
            DataContext = new RefBooksViewModel();
        }
    }
}
