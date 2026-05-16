using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Services;

namespace WarehouseDataTests
{
    [TestClass]
    public class OrgServiceTests
    {
        ApplicationContext ctx;
        OrgService svc;

        [TestInitialize]
        public void Init()
        {
            ctx = new ApplicationContext();
            svc = new OrgService(ctx);
        }

        [TestMethod]
        public void GetAll_ReturnsData()
        {
            Assert.IsTrue(svc.GetAll().Any());
        }

        [TestMethod]
        public void Get_Exists()
        {
            var id = ctx.orgs[0].Id;
            Assert.IsNotNull(svc.Get(id));
        }

        [TestMethod]
        public void Get_NotExists()
        {
            Assert.IsNull(svc.Get(-1));
        }

        [TestMethod]
        public void Add_Valid()
        {
            var o = svc.Add("Тест ООО");
            Assert.AreEqual("Тест ООО", o.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_Empty()
        {
            svc.Add("  ");
        }

        [TestMethod]
        public void Update_Valid()
        {
            var id = ctx.orgs[0].Id;
            svc.Update(id, "Новое");
            Assert.AreEqual("Новое", svc.Get(id).Name);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Update_Empty()
        {
            svc.Update(ctx.orgs[0].Id, "");
        }

        [TestMethod]
        public void Delete_ConfirmOk()
        {
            var o = svc.Add("DelMe");
            svc.Delete(o.Id, "DelMe");
            Assert.IsNull(svc.Get(o.Id));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Delete_ConfirmBad()
        {
            svc.Delete(ctx.orgs[0].Id, "wrong");
        }
    }
}
