namespace WarehouseData.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int OrgId { get; set; }

        public Warehouse() { }

        public Warehouse(int id, string name, string addr, int orgId)
        {
            Id = id;
            Name = name;
            Address = addr;
            OrgId = orgId;
        }
    }
}
