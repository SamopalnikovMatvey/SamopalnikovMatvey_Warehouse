using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class InvoiceService
    {
        ApplicationContext ctx;

        public InvoiceService(ApplicationContext c) { ctx = c; }

        public List<Invoice> ByWh(int whId)
        {
            return ctx.invoices.Where(i => i.WhId == whId).ToList();
        }

        public Invoice Get(int id)
        {
            return ctx.invoices.FirstOrDefault(i => i.Id == id);
        }

        public Invoice Create(int whId, bool incoming)
        {
            var inv = new Invoice
            {
                Id = ctx.NextInvId(),
                WhId = whId,
                Incoming = incoming,
                Posted = false,
                Date = DateTime.Now
            };
            ctx.invoices.Add(inv);
            return inv;
        }

        public void AddLine(int invId, int prodId, int qty)
        {
            if (qty <= 0) throw new ArgumentException("Кол-во должно быть > 0");
            var inv = Get(invId);
            if (inv == null || inv.Posted) throw new InvalidOperationException("Накладная недоступна");
            var prod = ctx.products.FirstOrDefault(p => p.Id == prodId && p.WhId == inv.WhId);
            if (prod == null) throw new ArgumentException("Товар не на этом складе");

            var line = inv.Lines.FirstOrDefault(l => l.ProductId == prodId);
            if (line != null) line.Qty += qty;
            else inv.Lines.Add(new InvoiceLine { ProductId = prodId, Qty = qty });
        }

        public void Post(int invId)
        {
            var inv = Get(invId);
            if (inv == null) throw new InvalidOperationException("Нет накладной");
            if (inv.Posted) throw new InvalidOperationException("Уже проведена");
            if (inv.Lines.Count == 0) throw new InvalidOperationException("Пустая накладная");

            foreach (var ln in inv.Lines)
            {
                var p = ctx.products.First(x => x.Id == ln.ProductId);
                if (inv.Incoming)
                    p.Stock += ln.Qty;
                else
                {
                    if (p.Stock < ln.Qty)
                        throw new InvalidOperationException("Не хватает: " + p.Name);
                    p.Stock -= ln.Qty;
                }
            }
            inv.Posted = true;
        }

        public void Delete(int invId)
        {
            var inv = Get(invId);
            if (inv == null) return;
            if (inv.Posted) throw new InvalidOperationException("Проведённую нельзя удалить");
            ctx.invoices.Remove(inv);
        }
    }
}
