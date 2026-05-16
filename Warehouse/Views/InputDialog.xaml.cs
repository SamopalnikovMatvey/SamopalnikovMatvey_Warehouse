using System.Windows;
using Warehouse.ViewModels;

namespace Warehouse.Views
{
    public partial class InputDialog : Window
    {
        public string ResultText { get; private set; }

        public InputDialog(string prompt, string def = "")
        {
            InitializeComponent();
            var vm = new InputViewModel(prompt, def);
            vm.RequestClose += ok =>
            {
                if (ok) ResultText = vm.Text;
                DialogResult = ok;
            };
            DataContext = vm;
        }
    }
}
