using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseDataTests
{
    [TestClass]
    public class ProductServiceTests
    {
        ApplicationContext ctx;
        ProductService svc;

        [TestInitialize]
        public void Init()
        {
            ctx = new ApplicationContext();
            svc = new ProductService(ctx);
        }

        [TestMethod]
        public void ByWh_All()
        {
            Assert.IsTrue(svc.ByWh(ctx.whs[0].Id, "").Any());
        }

        [TestMethod]
        public void ByWh_Search()
        {
            var list = svc.ByWh(ctx.whs[0].Id, "Ноут");
            Assert.IsTrue(list.Any(p => p.Name.Contains("Ноут")));
        }

        [TestMethod]
        public void Get_Exists()
        {
            var p = ctx.products[0];
            Assert.IsNotNull(svc.Get(p.Id));
        }

        [TestMethod]
        public void Get_NotExists()
        {
            Assert.IsNull(svc.Get(-1));
        }

        [TestMethod]
        public void Add_Update_Delete()
        {
            int wh = ctx.whs[0].Id;
            var p = new Product { WhId = wh, Name = "X", Article = "a", CategoryId = 1, ManufacturerId = 1, SupplierId = 1, Price = 10 };
            svc.Add(p);
            p.Name = "Y";
            svc.Update(p);
            Assert.AreEqual("Y", svc.Get(p.Id).Name);
            svc.Delete(p.Id);
            Assert.IsNull(svc.Get(p.Id));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_BadPrice()
        {
            svc.Add(new Product { WhId = 1, Name = "x", Price = -1 });
        }

        [TestMethod]
        public void ImportFromCsv_Works()
        {
            int wh = ctx.whs[0].Id;
            string path = Path.Combine(Path.GetTempPath(), "wh_import_test.csv");
            File.WriteAllText(path, "ИмпортТест;Z1;1;1;1;100;0;;3");
            int n = svc.ImportFromCsv(wh, path);
            Assert.AreEqual(1, n);
            Assert.IsTrue(svc.ByWh(wh, "Импорт").Any());
            File.Delete(path);
        }
    }
}
