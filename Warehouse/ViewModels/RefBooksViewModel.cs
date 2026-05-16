using System;
using System.Collections.Generic;
using System.Windows;
using Warehouse.Views;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class RefBooksViewModel : ViewModelBase
    {
        Category _selCat;
        Manufacturer _selMan;
        Supplier _selSup;

        public RefBooksViewModel()
        {
            Reload();
            AddCatCmd = new RelayCommand(AddCat);
            DelCatCmd = new RelayCommand(DelCat, () => SelCat != null);
            AddManCmd = new RelayCommand(AddMan);
            DelManCmd = new RelayCommand(DelMan, () => SelMan != null);
            AddSupCmd = new RelayCommand(AddSup);
            DelSupCmd = new RelayCommand(DelSup, () => SelSup != null);
        }

        public List<Category> Categories { get; private set; }
        public List<Manufacturer> Manufacturers { get; private set; }
        public List<Supplier> Suppliers { get; private set; }

        public Category SelCat
        {
            get { return _selCat; }
            set { _selCat = value; OnProp(); }
        }

        public Manufacturer SelMan
        {
            get { return _selMan; }
            set { _selMan = value; OnProp(); }
        }

        public Supplier SelSup
        {
            get { return _selSup; }
            set { _selSup = value; OnProp(); }
        }

        public RelayCommand AddCatCmd { get; private set; }
        public RelayCommand DelCatCmd { get; private set; }
        public RelayCommand AddManCmd { get; private set; }
        public RelayCommand DelManCmd { get; private set; }
        public RelayCommand AddSupCmd { get; private set; }
        public RelayCommand DelSupCmd { get; private set; }

        public void Reload()
        {
            Categories = AppData.Cats.GetCategories();
            Manufacturers = AppData.Cats.GetManufacturers();
            Suppliers = AppData.Cats.GetSuppliers();
            OnProp("Categories");
            OnProp("Manufacturers");
            OnProp("Suppliers");
        }

        void AddCat()
        {
            var dlg = new InputDialog("Категория:");
            if (dlg.ShowDialog() != true) return;
            try { AppData.Cats.AddCategory(dlg.ResultText); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void DelCat()
        {
            if (SelCat == null) return;
            AppData.Cats.DeleteCategory(SelCat.Id);
            SelCat = null;
            Reload();
        }

        void AddMan()
        {
            var dlg = new InputDialog("Производитель:");
            if (dlg.ShowDialog() != true) return;
            try { AppData.Cats.AddManufacturer(dlg.ResultText); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void DelMan()
        {
            if (SelMan == null) return;
            AppData.Cats.DeleteManufacturer(SelMan.Id);
            SelMan = null;
            Reload();
        }

        void AddSup()
        {
            var dlg = new InputDialog("Поставщик:");
            if (dlg.ShowDialog() != true) return;
            try { AppData.Cats.AddSupplier(dlg.ResultText); Reload(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void DelSup()
        {
            if (SelSup == null) return;
            AppData.Cats.DeleteSupplier(SelSup.Id);
            SelSup = null;
            Reload();
        }
    }
}
