using WarehouseData.Context;
using WarehouseData.Models;
using WarehouseData.Services;
using Wh = WarehouseData.Models.Warehouse;

namespace Warehouse
{
    public static class AppData
    {
        public static ApplicationContext Ctx = new ApplicationContext();
        public static OrgService Orgs = new OrgService(Ctx);
        public static WhService Whs = new WhService(Ctx);
        public static ProductService Prods = new ProductService(Ctx);
        public static InvoiceService Invs = new InvoiceService(Ctx);
        public static CatalogService Cats = new CatalogService(Ctx);

        public static Organization CurOrg;
        public static Wh CurWh;
    }
}
