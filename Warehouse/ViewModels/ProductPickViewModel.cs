using System.Collections.Generic;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class ProductPickViewModel : ViewModelBase
    {
        Product _picked;

        public ProductPickViewModel(List<Product> items)
        {
            Items = items;
            OkCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(true); }, () => Selected != null);
        }

        public List<Product> Items { get; private set; }

        public Product Selected
        {
            get { return _picked; }
            set { _picked = value; OnProp(); }
        }

        public Product Picked { get { return Selected; } }

        public RelayCommand OkCmd { get; private set; }
        public event System.Action<bool> RequestClose;
    }
}
