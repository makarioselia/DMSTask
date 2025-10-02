namespace Model
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime AcquisitionDate { get; set; }
        public string Memo { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<DevicePropertyValue> DevicePropertyValues { get; set; }
    }

}
