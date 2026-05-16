using System;
using WarehouseData.Models;

namespace Warehouse.ViewModels
{
    public class InvoiceListRow
    {
        public Invoice Inv { get; set; }
        public int Id { get { return Inv.Id; } }
        public string TypeText { get { return Inv.TypeText; } }
        public string Date { get { return Inv.Date.ToString("dd.MM.yyyy HH:mm"); } }
        public string StatusText { get { return Inv.StatusText; } }
        public int LineCount { get { return Inv.Lines.Count; } }
    }
}
