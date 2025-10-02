using Model;

namespace Repository.InterFace
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetCategory(int id);
        Task<Category?> GetCategoryWithPropertiesAsync(int id);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category> AddCategoryAsync(Category category);
        Task<Category?> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(int id);
        Task<Category?> GetCategoryByIdAsync(int id);


    }
}
