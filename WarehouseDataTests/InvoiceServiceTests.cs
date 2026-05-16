using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Services;

namespace WarehouseDataTests
{
    [TestClass]
    public class InvoiceServiceTests
    {
        ApplicationContext ctx;
        InvoiceService svc;
        ProductService psvc;

        [TestInitialize]
        public void Init()
        {
            ctx = new ApplicationContext();
            svc = new InvoiceService(ctx);
            psvc = new ProductService(ctx);
        }

        [TestMethod]
        public void ByWh_Returns()
        {
            int wh = ctx.whs[0].Id;
            svc.Create(wh, true);
            Assert.IsTrue(svc.ByWh(wh).Any());
        }

        [TestMethod]
        public void Get_Exists()
        {
            var inv = svc.Create(ctx.whs[0].Id, true);
            Assert.IsNotNull(svc.Get(inv.Id));
        }

        [TestMethod]
        public void Get_NotExists()
        {
            Assert.IsNull(svc.Get(-1));
        }

        [TestMethod]
        public void Create_Incoming()
        {
            var inv = svc.Create(ctx.whs[0].Id, true);
            Assert.IsTrue(inv.Incoming);
            Assert.IsFalse(inv.Posted);
        }

        [TestMethod]
        public void AddLine_And_Post_Incoming()
        {
            int wh = ctx.whs[0].Id;
            var p = psvc.ByWh(wh, "")[0];
            int was = p.Stock;
            var inv = svc.Create(wh, true);
            svc.AddLine(inv.Id, p.Id, 2);
            svc.Post(inv.Id);
            Assert.AreEqual(was + 2, psvc.Get(p.Id).Stock);
        }

        [TestMethod]
        public void Post_Outgoing()
        {
            int wh = ctx.whs[0].Id;
            var p = psvc.ByWh(wh, "")[0];
            int was = p.Stock;
            var inv = svc.Create(wh, false);
            svc.AddLine(inv.Id, p.Id, 1);
            svc.Post(inv.Id);
            Assert.AreEqual(was - 1, psvc.Get(p.Id).Stock);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Post_NotEnoughStock()
        {
            int wh = ctx.whs[0].Id;
            var p = psvc.ByWh(wh, "")[0];
            var inv = svc.Create(wh, false);
            svc.AddLine(inv.Id, p.Id, 999999);
            svc.Post(inv.Id);
        }

        [TestMethod]
        public void Delete_Draft()
        {
            var inv = svc.Create(ctx.whs[0].Id, true);
            svc.Delete(inv.Id);
            Assert.IsNull(svc.Get(inv.Id));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Delete_Posted()
        {
            int wh = ctx.whs[0].Id;
            var p = psvc.ByWh(wh, "")[0];
            var inv = svc.Create(wh, true);
            svc.AddLine(inv.Id, p.Id, 1);
            svc.Post(inv.Id);
            svc.Delete(inv.Id);
        }
    }
}
