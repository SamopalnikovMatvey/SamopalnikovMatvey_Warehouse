using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WarehouseData.Models;

namespace WarehouseData.Context
{
    public class ApplicationContext
    {
        public ObservableCollection<Organization> orgs = new ObservableCollection<Organization>();
        public ObservableCollection<Warehouse> whs = new ObservableCollection<Warehouse>();
        public List<Product> products = new List<Product>();
        public List<Invoice> invoices = new List<Invoice>();
        public List<Category> categories = new List<Category>();
        public List<Manufacturer> manufacturers = new List<Manufacturer>();
        public List<Supplier> suppliers = new List<Supplier>();

        int _orgId = 1, _whId = 1, _prodId = 1, _invId = 1;

        public ApplicationContext()
        {
            Fill();
        }

        public int NextOrgId() { return _orgId++; }
        public int NextWhId() { return _whId++; }
        public int NextProdId() { return _prodId++; }
        public int NextInvId() { return _invId++; }

        void Fill()
        {
            categories.Add(new Category { Id = 1, Name = "Электроника" });
            categories.Add(new Category { Id = 2, Name = "Мебель" });
            categories.Add(new Category { Id = 3, Name = "Продукты" });
            manufacturers.Add(new Manufacturer { Id = 1, Name = "Samsung" });
            manufacturers.Add(new Manufacturer { Id = 2, Name = "IKEA" });
            manufacturers.Add(new Manufacturer { Id = 3, Name = "Местный завод" });
            suppliers.Add(new Supplier { Id = 1, Name = "ОптТорг" });
            suppliers.Add(new Supplier { Id = 2, Name = "Снабженец" });

            var o1 = new Organization(NextOrgId(), "СеверЛогистик, ООО");
            var o2 = new Organization(NextOrgId(), "ТехноСнаб АО");
            var o3 = new Organization(NextOrgId(), "МегаОпт Торг");
            var o4 = new Organization(NextOrgId(), "Восток-Склад");
            orgs.Add(o1);
            orgs.Add(o2);
            orgs.Add(o3);
            orgs.Add(o4);

            int w1 = AddWh(o1.Id, "Центральный", "Москва");
            int w2 = AddWh(o1.Id, "Филиал Север", "СПб");
            int w3 = AddWh(o2.Id, "Комплектующие", "Казань");
            int w4 = AddWh(o2.Id, "Резерв", "Казань-2");
            int w5 = AddWh(o3.Id, "Опт А", "Екатеринбург");
            int w6 = AddWh(o3.Id, "Опт Б", "Екатеринбург");
            int w7 = AddWh(o4.Id, "База 1", "Новосибирск");
            int w8 = AddWh(o4.Id, "База 2", "Красноярск");

            AddProd(w1, "Ноутбук", 1, 1, 1, 45000, 5, 0);
            AddProd(w1, "Монитор", 1, 1, 1, 12000, 12, 5);
            AddProd(w1, "Клавиатура", 1, 1, 2, 2500, 30, 0);
            AddProd(w1, "Мышь", 1, 1, 2, 900, 40, 10);
            AddProd(w1, "Наушники", 1, 1, 1, 3500, 15, 0);

            AddProd(w2, "Принтер", 1, 1, 2, 8000, 8, 0);
            AddProd(w2, "Сканер", 1, 1, 2, 6000, 6, 5);
            AddProd(w2, "Роутер", 1, 1, 1, 4000, 20, 0);

            AddProd(w3, "Плата", 1, 3, 2, 5000, 25, 0);
            AddProd(w3, "Блок питания", 1, 3, 2, 3500, 18, 0);
            AddProd(w3, "Корпус", 1, 3, 1, 2800, 10, 15);
            AddProd(w3, "ОЗУ 16GB", 1, 1, 2, 4200, 22, 0);

            AddProd(w4, "Кабель HDMI", 1, 3, 2, 350, 100, 0);
            AddProd(w4, "USB-хаб", 1, 1, 2, 800, 45, 0);

            AddProd(w5, "Диван", 2, 2, 1, 25000, 3, 0);
            AddProd(w5, "Стол", 2, 2, 1, 8000, 7, 5);
            AddProd(w5, "Стул", 2, 2, 1, 3500, 15, 0);
            AddProd(w5, "Шкаф", 2, 2, 2, 12000, 4, 10);

            AddProd(w6, "Кровать", 2, 2, 1, 18000, 2, 0);
            AddProd(w6, "Тумба", 2, 2, 2, 4500, 9, 0);

            AddProd(w7, "Вода 0.5", 3, 3, 2, 25, 200, 0);
            AddProd(w7, "Сок 1л", 3, 3, 2, 80, 150, 0);
            AddProd(w7, "Печенье", 3, 3, 1, 60, 80, 5);
            AddProd(w7, "Крупа", 3, 3, 2, 55, 120, 0);
            AddProd(w7, "Масло", 3, 3, 1, 110, 90, 0);

            AddProd(w8, "Сахар", 3, 3, 2, 45, 70, 0);
            AddProd(w8, "Соль", 3, 3, 2, 30, 100, 0);
            AddProd(w8, "Макароны", 3, 3, 1, 50, 85, 0);
        }

        int AddWh(int orgId, string name, string addr)
        {
            var w = new Warehouse(NextWhId(), name, addr, orgId);
            whs.Add(w);
            return w.Id;
        }

        void AddProd(int whId, string name, int cat, int man, int sup, decimal price, int stock, decimal disc)
        {
            int id = NextProdId();
            var p = new Product
            {
                Id = id,
                WhId = whId,
                Name = name,
                Article = "A" + id,
                CategoryId = cat,
                ManufacturerId = man,
                SupplierId = sup,
                Price = price,
                Stock = stock,
                DiscountPct = disc,
                PhotoPath = ""
            };
            p.CategoryName = categories.First(c => c.Id == cat).Name;
            p.ManufacturerName = manufacturers.First(m => m.Id == man).Name;
            p.SupplierName = suppliers.First(s => s.Id == sup).Name;
            products.Add(p);
        }
    }
}
