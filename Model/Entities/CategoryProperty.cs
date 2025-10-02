namespace Model
{
    public class CategoryProperty
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int PropertyId { get; set; }
        public DeviceProperty Property { get; set; }
    }

}
