namespace WarehouseData.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int WhId { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public int CategoryId { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public decimal DiscountPct { get; set; }
        public string PhotoPath { get; set; }

        public string CategoryName { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
    }
}
