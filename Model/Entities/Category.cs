namespace Model
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }

        public ICollection<CategoryProperty> CategoryProperties { get; set; }
        public ICollection<Device> Devices { get; set; }
    }

}
