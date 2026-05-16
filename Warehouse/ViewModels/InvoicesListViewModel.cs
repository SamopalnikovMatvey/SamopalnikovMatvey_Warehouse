using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Warehouse.Views;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class InvoicesListViewModel : ViewModelBase
    {
        InvoiceListRow _sel;

        public InvoicesListViewModel()
        {
            Rows = new ObservableCollection<InvoiceListRow>();
            Reload();

            CreateInCmd = new RelayCommand(() => Create(true));
            CreateOutCmd = new RelayCommand(() => Create(false));
            OpenCmd = new RelayCommand(Open, () => Selected != null);
            DelCmd = new RelayCommand(Delete, () => Selected != null);
            CloseCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(); });
        }

        public ObservableCollection<InvoiceListRow> Rows { get; private set; }

        public InvoiceListRow Selected
        {
            get { return _sel; }
            set { _sel = value; OnProp(); }
        }

        public RelayCommand CreateInCmd { get; private set; }
        public RelayCommand CreateOutCmd { get; private set; }
        public RelayCommand OpenCmd { get; private set; }
        public RelayCommand DelCmd { get; private set; }
        public RelayCommand CloseCmd { get; private set; }
        public event Action RequestClose;

        public void Reload()
        {
            Rows.Clear();
            if (AppData.CurWh == null) return;
            foreach (var i in AppData.Invs.ByWh(AppData.CurWh.Id))
                Rows.Add(new InvoiceListRow { Inv = i });
        }

        void Create(bool incoming)
        {
            if (AppData.CurWh == null) return;
            var inv = AppData.Invs.Create(AppData.CurWh.Id, incoming);
            new InvoiceWindow(inv).ShowDialog();
            Reload();
        }

        void Open()
        {
            if (Selected == null) { MessageBox.Show("Выберите накладную"); return; }
            new InvoiceWindow(Selected.Inv).ShowDialog();
            Reload();
        }

        void Delete()
        {
            if (Selected == null) return;
            if (MessageBox.Show("Удалить накладную №" + Selected.Id + "?", "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try
            {
                AppData.Invs.Delete(Selected.Inv.Id);
                Reload();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
