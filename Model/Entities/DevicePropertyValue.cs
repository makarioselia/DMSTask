namespace Model
{
    public class DevicePropertyValue
    {
        public int Id { get; set; }

        public int DeviceId { get; set; }
        public Device Device { get; set; }

        public int PropertyId { get; set; }
        public DeviceProperty Property { get; set; }

        public string Value { get; set; }  // نخليه string علشان يستوعب أي نوع (IP, Text, Number...)
    }
}
