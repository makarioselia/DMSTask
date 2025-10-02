using Model;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class CategoryWithPropertiesViewModel
    {
        [Required]
        public Category Category { get; set; } = new Category();
        public List<DeviceProperty> Properties { get; set; } = new List<DeviceProperty>();
    }
}
