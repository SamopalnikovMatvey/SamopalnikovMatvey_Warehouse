using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class CatalogService
    {
        ApplicationContext ctx;

        public CatalogService(ApplicationContext c) { ctx = c; }

        public List<Category> GetCategories() { return ctx.categories.ToList(); }
        public List<Manufacturer> GetManufacturers() { return ctx.manufacturers.ToList(); }
        public List<Supplier> GetSuppliers() { return ctx.suppliers.ToList(); }

        public Category AddCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Пустое имя");
            var x = new Category { Id = ctx.categories.Count > 0 ? ctx.categories.Max(c => c.Id) + 1 : 1, Name = name.Trim() };
            ctx.categories.Add(x);
            return x;
        }

        public Manufacturer AddManufacturer(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Пустое имя");
            var x = new Manufacturer { Id = ctx.manufacturers.Count > 0 ? ctx.manufacturers.Max(m => m.Id) + 1 : 1, Name = name.Trim() };
            ctx.manufacturers.Add(x);
            return x;
        }

        public Supplier AddSupplier(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Пустое имя");
            var x = new Supplier { Id = ctx.suppliers.Count > 0 ? ctx.suppliers.Max(s => s.Id) + 1 : 1, Name = name.Trim() };
            ctx.suppliers.Add(x);
            return x;
        }

        public void DeleteCategory(int id)
        {
            var x = ctx.categories.FirstOrDefault(c => c.Id == id);
            if (x != null) ctx.categories.Remove(x);
        }

        public void DeleteManufacturer(int id)
        {
            var x = ctx.manufacturers.FirstOrDefault(m => m.Id == id);
            if (x != null) ctx.manufacturers.Remove(x);
        }

        public void DeleteSupplier(int id)
        {
            var x = ctx.suppliers.FirstOrDefault(s => s.Id == id);
            if (x != null) ctx.suppliers.Remove(x);
        }
    }
}
