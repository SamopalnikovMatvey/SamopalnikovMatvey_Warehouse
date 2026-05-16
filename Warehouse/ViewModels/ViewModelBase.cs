using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Warehouse.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnProp([CallerMemberName] string n = null)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(n));
        }
    }
}
