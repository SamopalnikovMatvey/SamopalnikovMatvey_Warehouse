using System;
using System.Windows;
using Warehouse.Views;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class OrganizationsViewModel : ViewModelBase
    {
        Organization _sel;

        public event Action<Organization> OpenRequested;

        public OrganizationsViewModel()
        {
            Orgs = AppData.Ctx.orgs;
            AddCmd = new RelayCommand(DoAdd);
            EditCmd = new RelayCommand(DoEdit, () => Selected != null);
            DelCmd = new RelayCommand(DoDel, () => Selected != null);
            OpenCmd = new RelayCommand(DoOpen, () => Selected != null);
            CloseCmd = new RelayCommand(() => Application.Current.Shutdown());
        }

        public System.Collections.ObjectModel.ObservableCollection<Organization> Orgs { get; private set; }

        public Organization Selected
        {
            get { return _sel; }
            set { _sel = value; OnProp(); OnProp("StatusText"); }
        }

        public string StatusText
        {
            get { return Selected != null ? Selected.Name : ""; }
        }

        public RelayCommand AddCmd { get; private set; }
        public RelayCommand EditCmd { get; private set; }
        public RelayCommand DelCmd { get; private set; }
        public RelayCommand OpenCmd { get; private set; }
        public RelayCommand CloseCmd { get; private set; }

        void DoAdd()
        {
            var dlg = new InputDialog("Наименование компании:");
            if (dlg.ShowDialog() != true) return;
            try { AppData.Orgs.Add(dlg.ResultText); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        void DoEdit()
        {
            var dlg = new InputDialog("Наименование компании:", Selected.Name);
            if (dlg.ShowDialog() != true) return;
            try { AppData.Orgs.Update(Selected.Id, dlg.ResultText); OnProp("StatusText"); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        void DoDel()
        {
            var dlg = new InputDialog("Введите название для подтверждения удаления:");
            if (dlg.ShowDialog() != true) return;
            try { AppData.Orgs.Delete(Selected.Id, dlg.ResultText); Selected = null; }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        void DoOpen()
        {
            if (OpenRequested != null) OpenRequested(Selected);
        }
    }
}
