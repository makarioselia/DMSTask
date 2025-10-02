namespace Model
{
    public class DeviceProperty
    {
        public int Id { get; set; }
        public string Name { get; set; }       // ex: "Processor", "IP"
        public DevicePropertyType Type { get; set; }       // ex: string, int, bool
        public bool IsRequired { get; set; }   // true/false

        public ICollection<CategoryProperty> CategoryProperties { get; set; }
    }
}
