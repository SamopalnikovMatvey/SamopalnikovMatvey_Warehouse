using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseData.Context;
using WarehouseData.Services;

namespace WarehouseDataTests
{
    [TestClass]
    public class WhServiceTests
    {
        ApplicationContext ctx;
        WhService svc;

        [TestInitialize]
        public void Init()
        {
            ctx = new ApplicationContext();
            svc = new WhService(ctx);
        }

        [TestMethod]
        public void ByOrg_Returns()
        {
            Assert.IsTrue(svc.ByOrg(ctx.orgs[0].Id).Any());
        }

        [TestMethod]
        public void Get_Exists()
        {
            Assert.IsNotNull(svc.Get(ctx.whs[0].Id));
        }

        [TestMethod]
        public void Get_NotExists()
        {
            Assert.IsNull(svc.Get(-99));
        }

        [TestMethod]
        public void Add_Valid()
        {
            var w = svc.Add(ctx.orgs[0].Id, "Новый", "адр");
            Assert.IsNotNull(svc.Get(w.Id));
        }

        [TestMethod]
        public void Update_Valid()
        {
            var id = ctx.whs[0].Id;
            svc.Update(id, "X", "Y");
            Assert.AreEqual("X", svc.Get(id).Name);
        }

        [TestMethod]
        public void Delete_Valid()
        {
            var w = svc.Add(ctx.orgs[0].Id, "Tmp", "");
            svc.Delete(w.Id);
            Assert.IsNull(svc.Get(w.Id));
        }
    }
}
