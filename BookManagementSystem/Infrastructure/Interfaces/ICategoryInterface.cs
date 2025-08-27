using BookManagementSystem.Models;
using BookManagementSystem.ViewModel;

namespace BookManagementSystem.Infrastructure.Interfaces
{
    public interface ICategoryInterface
    {
        CategoryViewModel GetAllCategories();
        Task<Category> GetCategoryById(int id); 
        Category AddCategory(Category data);
        Task<Category> UpdateCategory(Category category);
        Task<bool> DeleteCategory(int id);

        List<CategoryClassifyViewModel> GetAllCategoriesClassified();
    }
}
