using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Warehouse.Helpers;
using Warehouse.Views;
using WarehouseData.Models;
using Wh = WarehouseData.Models.Warehouse;

namespace Warehouse.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        Wh _selWh;
        ProductRow _selProd;
        string _search = "";
        ObservableCollection<Wh> _whs = new ObservableCollection<Wh>();
        ObservableCollection<ProductRow> _prods = new ObservableCollection<ProductRow>();

        public MainViewModel()
        {
            ReloadWhs();
            WhAddCmd = new RelayCommand(WhAdd);
            WhEditCmd = new RelayCommand(WhEdit, () => SelWh != null);
            WhDelCmd = new RelayCommand(WhDel, () => SelWh != null);
            ProdAddCmd = new RelayCommand(ProdAdd, () => SelWh != null);
            ProdEditCmd = new RelayCommand(ProdEdit, () => SelProd != null);
            ProdDelCmd = new RelayCommand(ProdDel, () => SelProd != null);
            ImportCmd = new RelayCommand(ImportCsv, () => SelWh != null);
            InvListCmd = new RelayCommand(InvList, () => SelWh != null);
            InvCreateCmd = new RelayCommand(() => InvCreate(true), () => SelWh != null);
            InvOutCmd = new RelayCommand(() => InvCreate(false), () => SelWh != null);
            InvEditCmd = new RelayCommand(InvList, () => SelWh != null);
            InvDelCmd = new RelayCommand(InvList, () => SelWh != null);
            RefBooksCmd = new RelayCommand(OpenRefBooks);
            ChangeOrgCmd = new RelayCommand(ChangeOrg);
            ExitCmd = new RelayCommand(() => Application.Current.Shutdown());
        }

        public string WindowTitle { get { return AppData.CurOrg != null ? AppData.CurOrg.Name : "Склад"; } }

        public string StatusText
        {
            get
            {
                if (AppData.CurOrg == null) return "";
                return AppData.CurOrg.Name + (SelWh != null ? "  |  Склад: " + SelWh.Name : "");
            }
        }

        public ObservableCollection<Wh> Warehouses { get { return _whs; } }
        public ObservableCollection<ProductRow> Products { get { return _prods; } }

        public Wh SelWh
        {
            get { return _selWh; }
            set { _selWh = value; OnProp(); OnProp("StatusText"); ReloadProds(); }
        }

        public ProductRow SelProd
        {
            get { return _selProd; }
            set { _selProd = value; OnProp(); }
        }

        public string Search
        {
            get { return _search; }
            set { _search = value; OnProp(); ReloadProds(); }
        }

        public RelayCommand WhAddCmd { get; private set; }
        public RelayCommand WhEditCmd { get; private set; }
        public RelayCommand WhDelCmd { get; private set; }
        public RelayCommand ProdAddCmd { get; private set; }
        public RelayCommand ProdEditCmd { get; private set; }
        public RelayCommand ProdDelCmd { get; private set; }
        public RelayCommand ImportCmd { get; private set; }
        public RelayCommand InvListCmd { get; private set; }
        public RelayCommand InvCreateCmd { get; private set; }
        public RelayCommand InvOutCmd { get; private set; }
        public RelayCommand InvEditCmd { get; private set; }
        public RelayCommand InvDelCmd { get; private set; }
        public RelayCommand RefBooksCmd { get; private set; }
        public RelayCommand ChangeOrgCmd { get; private set; }
        public RelayCommand ExitCmd { get; private set; }

        public void ReloadWhs()
        {
            _whs.Clear();
            foreach (var w in AppData.Whs.ByOrg(AppData.CurOrg.Id))
                _whs.Add(w);
            if (_whs.Count > 0) SelWh = _whs[0];
            else { SelWh = null; ReloadProds(); }
        }

        public void ReloadProds()
        {
            _prods.Clear();
            if (SelWh == null) return;
            foreach (var p in AppData.Prods.ByWh(SelWh.Id, Search))
                _prods.Add(new ProductRow { Product = p });
            OnProp("StatusText");
        }

        void WhAdd()
        {
            var n = new InputDialog("Название склада:");
            if (n.ShowDialog() != true) return;
            var a = new InputDialog("Адрес:");
            if (a.ShowDialog() != true) return;
            try { AppData.Whs.Add(AppData.CurOrg.Id, n.ResultText, a.ResultText); ReloadWhs(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        void WhEdit()
        {
            var n = new InputDialog("Название склада:", SelWh.Name);
            if (n.ShowDialog() != true) return;
            var a = new InputDialog("Адрес:", SelWh.Address);
            if (a.ShowDialog() != true) return;
            try { AppData.Whs.Update(SelWh.Id, n.ResultText, a.ResultText); ReloadWhs(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        void WhDel()
        {
            if (MessageBox.Show("Удалить склад?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            AppData.Whs.Delete(SelWh.Id);
            AppData.CurWh = null;
            ReloadWhs();
        }

        void ProdAdd()
        {
            AppData.CurWh = SelWh;
            var p = new Product { WhId = SelWh.Id, Stock = 0 };
            if (new ProductEditWindow(p, true).ShowDialog() == true) ReloadProds();
        }

        void ProdEdit()
        {
            var p = SelProd.Product;
            var copy = CopyProd(p);
            if (new ProductEditWindow(copy, false).ShowDialog() == true) ReloadProds();
        }

        void ProdDel()
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            AppData.Prods.Delete(SelProd.Product.Id);
            ReloadProds();
        }

        Product CopyProd(Product p)
        {
            return new Product
            {
                Id = p.Id, WhId = p.WhId, Name = p.Name, Article = p.Article,
                CategoryId = p.CategoryId, ManufacturerId = p.ManufacturerId, SupplierId = p.SupplierId,
                Price = p.Price, DiscountPct = p.DiscountPct, PhotoPath = p.PhotoPath, Stock = p.Stock
            };
        }

        void ImportCsv()
        {
            var dlg = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv|Все|*.*" };
            if (dlg.ShowDialog() != true) return;
            try
            {
                int n = AppData.Prods.ImportFromCsv(SelWh.Id, dlg.FileName);
                MessageBox.Show("Импортировано: " + n);
                ReloadProds();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Импорт"); }
        }

        void InvList()
        {
            AppData.CurWh = SelWh;
            new InvoicesListWindow().ShowDialog();
            ReloadProds();
        }

        void InvCreate(bool incoming)
        {
            AppData.CurWh = SelWh;
            var inv = AppData.Invs.Create(SelWh.Id, incoming);
            new InvoiceWindow(inv).ShowDialog();
            ReloadProds();
        }

        void OpenRefBooks()
        {
            new RefBooksWindow().ShowDialog();
        }

        void ChangeOrg()
        {
            new OrganizationsWindow().Show();
            var toClose = new System.Collections.Generic.List<Window>();
            foreach (Window w in Application.Current.Windows)
                if (w is MainWindow) toClose.Add(w);
            foreach (var w in toClose) w.Close();
        }

    }
}
