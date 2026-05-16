using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class OrgService
    {
        ApplicationContext ctx;
        public OrgService(ApplicationContext c)
        {
            ctx = c;
        }
        public IEnumerable<Organization> GetAll()
        {
            return ctx.orgs.ToList();
        }
        public Organization Get(int id)
        {
            return ctx.orgs.FirstOrDefault(o => o.Id == id);
        }
        public Organization Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Пустое название");
            var o = new Organization(ctx.NextOrgId(), name.Trim());
            ctx.orgs.Add(o);
            return o;
        }
        public void Update(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Пустое название");
            var o = Get(id);
            if (o == null) throw new InvalidOperationException("Нет такой организации");
            o.Name = name.Trim();
        }
        public void Delete(int id, string confirmName)
        {
            var o = Get(id);
            if (o == null) return;
            if (confirmName == null || o.Name.Trim() != confirmName.Trim())
                throw new ArgumentException("Название не совпало");
            var whIds = ctx.whs.Where(w => w.OrgId == id).Select(w => w.Id).ToList();
            foreach (var wid in whIds)
            {
                var wh = ctx.whs.FirstOrDefault(w => w.Id == wid);
                if (wh != null) ctx.whs.Remove(wh);
            }
            ctx.products.RemoveAll(p => whIds.Contains(p.WhId));
            ctx.invoices.RemoveAll(i => whIds.Contains(i.WhId));
            ctx.orgs.Remove(o);
        }
    }
}
