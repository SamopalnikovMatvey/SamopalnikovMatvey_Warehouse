using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Services;

namespace WarehouseDataTests
{
    [TestClass]
    public class CatalogServiceTests
    {
        ApplicationContext ctx;
        CatalogService svc;

        [TestInitialize]
        public void Init()
        {
            ctx = new ApplicationContext();
            svc = new CatalogService(ctx);
        }

        [TestMethod]
        public void GetCategories_Returns()
        {
            Assert.IsTrue(svc.GetCategories().Any());
        }

        [TestMethod]
        public void GetManufacturers_Returns()
        {
            Assert.IsTrue(svc.GetManufacturers().Any());
        }

        [TestMethod]
        public void GetSuppliers_Returns()
        {
            Assert.IsTrue(svc.GetSuppliers().Any());
        }

        [TestMethod]
        public void AddCategory_Works()
        {
            int n = svc.GetCategories().Count;
            svc.AddCategory("Новая кат");
            Assert.AreEqual(n + 1, svc.GetCategories().Count);
        }

        [TestMethod]
        public void AddManufacturer_Works()
        {
            svc.AddManufacturer("Новый завод");
            Assert.IsTrue(svc.GetManufacturers().Any(m => m.Name == "Новый завод"));
        }

        [TestMethod]
        public void AddSupplier_Works()
        {
            svc.AddSupplier("Новый поставщик");
            Assert.IsTrue(svc.GetSuppliers().Any(s => s.Name == "Новый поставщик"));
        }

        [TestMethod]
        public void DeleteCategory_Works()
        {
            var c = svc.AddCategory("УдалитьКат");
            svc.DeleteCategory(c.Id);
            Assert.IsFalse(svc.GetCategories().Any(x => x.Id == c.Id));
        }

        [TestMethod]
        public void DeleteManufacturer_Works()
        {
            var m = svc.AddManufacturer("УдалитьМан");
            svc.DeleteManufacturer(m.Id);
            Assert.IsFalse(svc.GetManufacturers().Any(x => x.Id == m.Id));
        }

        [TestMethod]
        public void DeleteSupplier_Works()
        {
            var s = svc.AddSupplier("УдалитьСуп");
            svc.DeleteSupplier(s.Id);
            Assert.IsFalse(svc.GetSuppliers().Any(x => x.Id == s.Id));
        }
    }
}
