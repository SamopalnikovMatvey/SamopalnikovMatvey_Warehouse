using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using Microsoft.Win32;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class ProductEditViewModel : ViewModelBase
    {
        Product _p;
        bool _isNew;
        string _name, _article, _priceText, _discText, _photoPath;

        public ProductEditViewModel(Product p, bool isNew)
        {
            _p = p;
            _isNew = isNew;
            Name = p.Name ?? "";
            Article = p.Article ?? "";
            PriceText = p.Price.ToString(CultureInfo.InvariantCulture);
            DiscText = p.DiscountPct.ToString(CultureInfo.InvariantCulture);
            PhotoPath = p.PhotoPath ?? "";

            Categories = AppData.Ctx.categories;
            Manufacturers = AppData.Ctx.manufacturers;
            Suppliers = AppData.Ctx.suppliers;

            foreach (var c in Categories)
                if (c.Id == p.CategoryId) { SelCat = c; break; }
            foreach (var m in Manufacturers)
                if (m.Id == p.ManufacturerId) { SelMan = m; break; }
            foreach (var s in Suppliers)
                if (s.Id == p.SupplierId) { SelSup = s; break; }

            BrowseCmd = new RelayCommand(BrowsePhoto);
            SaveCmd = new RelayCommand(Save);
            CancelCmd = new RelayCommand(() => { if (RequestClose != null) RequestClose(false); });
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnProp(); }
        }

        public string Article
        {
            get { return _article; }
            set { _article = value; OnProp(); }
        }

        public string PriceText
        {
            get { return _priceText; }
            set { _priceText = value; OnProp(); }
        }

        public string DiscText
        {
            get { return _discText; }
            set { _discText = value; OnProp(); }
        }

        public string PhotoPath
        {
            get { return _photoPath; }
            set { _photoPath = value; OnProp(); }
        }

        public List<Category> Categories { get; private set; }
        public List<Manufacturer> Manufacturers { get; private set; }
        public List<Supplier> Suppliers { get; private set; }

        Category _selCat;
        Manufacturer _selMan;
        Supplier _selSup;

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

        public RelayCommand BrowseCmd { get; private set; }
        public RelayCommand SaveCmd { get; private set; }
        public RelayCommand CancelCmd { get; private set; }
        public event Action<bool> RequestClose;

        void BrowsePhoto()
        {
            var dlg = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp|Все|*.*" };
            if (dlg.ShowDialog() == true) PhotoPath = dlg.FileName;
        }

        void Save()
        {
            try
            {
                _p.Name = Name;
                _p.Article = Article;
                _p.Price = decimal.Parse(PriceText.Replace(',', '.'), CultureInfo.InvariantCulture);
                _p.DiscountPct = decimal.Parse(DiscText.Replace(',', '.'), CultureInfo.InvariantCulture);
                _p.PhotoPath = PhotoPath;
                if (SelCat == null || SelMan == null || SelSup == null)
                    throw new Exception("Выберите справочники");
                _p.CategoryId = SelCat.Id;
                _p.ManufacturerId = SelMan.Id;
                _p.SupplierId = SelSup.Id;

                if (_isNew) AppData.Prods.Add(_p);
                else AppData.Prods.Update(_p);

                if (RequestClose != null) RequestClose(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}
