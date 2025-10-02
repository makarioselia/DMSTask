using Model;

namespace DTO
{
    public class DeviceCreateViewModel
    {
        public Device Device { get; set; } = new Device();
        public int SelectedCategoryId { get; set; }  // الكاتيجوري المختارة
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}
