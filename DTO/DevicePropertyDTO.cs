namespace DTO
{
    public class DevicePropertyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }       // ex: "Processor", "IP"
        public string Type { get; set; }       // ex: string, int, bool
        public bool IsRequired { get; set; }   // true/false
    }
}
