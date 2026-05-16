using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Warehouse.Views;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class InvoiceViewModel : ViewModelBase
    {
        Invoice _inv;

        public InvoiceViewModel(Invoice inv)
        {
            _inv = inv;
            Header = (inv.Incoming ? "Входящая" : "Исходящая") + " №" + inv.Id + (inv.Posted ? " (проведена)" : "");
            Lines = new ObservableCollection<InvoiceLineRow>();
            ReloadLines();

            AddLineCmd = new RelayCommand(AddLine, () => !_inv.Posted);
            PostCmd = new RelayCommand(Post, () => !_inv.Posted);
            CloseCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(); });
        }

        public string Header { get; private set; }
        public ObservableCollection<InvoiceLineRow> Lines { get; private set; }

        public RelayCommand AddLineCmd { get; private set; }
        public RelayCommand PostCmd { get; private set; }
        public RelayCommand CloseCmd { get; private set; }
        public event Action RequestClose;

        void ReloadLines()
        {
            Lines.Clear();
            foreach (var ln in _inv.Lines)
            {
                var p = AppData.Ctx.products.FirstOrDefault(x => x.Id == ln.ProductId);
                Lines.Add(new InvoiceLineRow
                {
                    ProductId = ln.ProductId,
                    Qty = ln.Qty,
                    ProdName = p != null ? p.Name : "?"
                });
            }
        }

        void AddLine()
        {
            if (AppData.CurWh == null) return;
            var prods = AppData.Prods.ByWh(AppData.CurWh.Id, "");
            if (prods.Count == 0) { MessageBox.Show("Нет товаров"); return; }

            var pick = new ProductPickWindow(prods);
            if (pick.ShowDialog() != true || pick.Vm.Picked == null) return;

            var qtyDlg = new InputDialog("Количество:");
            if (qtyDlg.ShowDialog() != true) return;
            int qty;
            if (!int.TryParse(qtyDlg.ResultText, out qty))
            {
                MessageBox.Show("Введите целое число");
                return;
            }
            try
            {
                AppData.Invs.AddLine(_inv.Id, pick.Vm.Picked.Id, qty);
                ReloadLines();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void Post()
        {
            try
            {
                AppData.Invs.Post(_inv.Id);
                Header = (_inv.Incoming ? "Входящая" : "Исходящая") + " №" + _inv.Id + " (проведена)";
                OnProp("Header");
                MessageBox.Show("Проведено");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
