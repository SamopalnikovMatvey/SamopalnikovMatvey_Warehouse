using System;
using System.Collections.Generic;

namespace WarehouseData.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int WhId { get; set; }
        public bool Incoming { get; set; }
        public bool Posted { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();

        public string TypeText { get { return Incoming ? "Входящая" : "Исходящая"; } }
        public string StatusText { get { return Posted ? "Проведена" : "Черновик"; } }
    }

    public class InvoiceLine
    {
        public int ProductId { get; set; }
        public int Qty { get; set; }
    }
}
