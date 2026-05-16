using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class WhService
    {
        ApplicationContext ctx;

        public WhService(ApplicationContext c) { ctx = c; }

        public List<Warehouse> ByOrg(int orgId)
        {
            return ctx.whs.Where(w => w.OrgId == orgId).ToList();
        }

        public Warehouse Get(int id)
        {
            return ctx.whs.FirstOrDefault(w => w.Id == id);
        }

        public Warehouse Add(int orgId, string name, string addr)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название склада пустое");
            var w = new Warehouse(ctx.NextWhId(), name.Trim(), addr ?? "", orgId);
            ctx.whs.Add(w);
            return w;
        }

        public void Update(int id, string name, string addr)
        {
            var w = Get(id);
            if (w == null) throw new InvalidOperationException("Склад не найден");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название склада пустое");
            w.Name = name.Trim();
            w.Address = addr ?? "";
        }

        public void Delete(int id)
        {
            var w = Get(id);
            if (w == null) return;
            ctx.products.RemoveAll(p => p.WhId == id);
            ctx.invoices.RemoveAll(i => i.WhId == id);
            ctx.whs.Remove(w);
        }
    }
}
