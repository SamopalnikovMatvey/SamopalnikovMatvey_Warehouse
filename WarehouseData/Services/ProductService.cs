using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using WarehouseData.Context;
using WarehouseData.Models;

namespace WarehouseData.Services
{
    public class ProductService
    {
        ApplicationContext ctx;

        public ProductService(ApplicationContext c) { ctx = c; }

        public List<Product> ByWh(int whId, string search)
        {
            var q = ctx.products.Where(p => p.WhId == whId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(p => (p.Name != null && p.Name.ToLower().Contains(s))
                    || (p.Article != null && p.Article.ToLower().Contains(s)));
            }
            return q.ToList();
        }

        public Product Get(int id)
        {
            return ctx.products.FirstOrDefault(p => p.Id == id);
        }

        void FillNames(Product p)
        {
            var cat = ctx.categories.FirstOrDefault(c => c.Id == p.CategoryId);
            var man = ctx.manufacturers.FirstOrDefault(m => m.Id == p.ManufacturerId);
            var sup = ctx.suppliers.FirstOrDefault(s => s.Id == p.SupplierId);
            p.CategoryName = cat != null ? cat.Name : "";
            p.ManufacturerName = man != null ? man.Name : "";
            p.SupplierName = sup != null ? sup.Name : "";
        }

        public Product Add(Product p)
        {
            Validate(p);
            p.Id = ctx.NextProdId();
            FillNames(p);
            ctx.products.Add(p);
            return p;
        }

        public void Update(Product p)
        {
            Validate(p);
            var old = Get(p.Id);
            if (old == null) throw new InvalidOperationException("Товар не найден");
            old.Name = p.Name;
            old.Article = p.Article;
            old.CategoryId = p.CategoryId;
            old.ManufacturerId = p.ManufacturerId;
            old.SupplierId = p.SupplierId;
            old.Price = p.Price;
            old.DiscountPct = p.DiscountPct;
            old.PhotoPath = p.PhotoPath;
            FillNames(old);
        }

        public void Delete(int id)
        {
            var p = Get(id);
            if (p != null) ctx.products.Remove(p);
        }

        void Validate(Product p)
        {
            if (p == null) throw new ArgumentNullException("p");
            if (string.IsNullOrWhiteSpace(p.Name))
                throw new ArgumentException("Наименование пустое");
            if (p.Price < 0)
                throw new ArgumentException("Цена должна быть >= 0");
            if (p.DiscountPct < 0 || p.DiscountPct > 100)
                throw new ArgumentException("Скидка от 0 до 100");
        }

        public int ImportFromCsv(int whId, string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не найден");
            int n = 0;
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                var p = ParseCsvLine(whId, line);
                if (p != null) { Add(p); n++; }
            }
            return n;
        }

        Product ParseCsvLine(int whId, string line)
        {
            var p = line.Split(';');
            if (p.Length < 6) throw new ArgumentException("Неверный формат строки: " + line);
            var prod = new Product
            {
                WhId = whId,
                Name = p[0].Trim(),
                Article = p.Length > 1 ? p[1].Trim() : "",
                CategoryId = int.Parse(p[2]),
                ManufacturerId = int.Parse(p[3]),
                SupplierId = int.Parse(p[4]),
                Price = decimal.Parse(p[5].Replace(',', '.'), CultureInfo.InvariantCulture),
                DiscountPct = p.Length > 6 ? decimal.Parse(p[6].Replace(',', '.'), CultureInfo.InvariantCulture) : 0,
                PhotoPath = p.Length > 7 ? p[7].Trim() : "",
                Stock = p.Length > 8 ? int.Parse(p[8]) : 0
            };
            return prod;
        }
    }
}
