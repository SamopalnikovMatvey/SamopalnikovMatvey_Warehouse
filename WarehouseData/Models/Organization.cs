namespace WarehouseData.Models
{
    public class Organization
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Organization() { }

        public Organization(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
