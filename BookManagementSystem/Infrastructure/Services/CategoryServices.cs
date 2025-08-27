using BookManagementSystem.Data;
using BookManagementSystem.Infrastructure.Interfaces;
using BookManagementSystem.Models;
using BookManagementSystem.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Infrastructure.Services
{
    public class CategoryServices : ICategoryInterface
    {
       private readonly BookManagementContext _context;

        public CategoryServices(BookManagementContext context)
        {
            _context = context;
        }

        //Display the details -Admin Priviledge
        public CategoryViewModel GetAllCategories()
        {
            var categories=_context.Categories.Include(b=>b.Books)
                .Where(c=>!c.IsDeleted)
                .ToList();               // Load Categories

            // filter the book for each category
            foreach (var category in categories)
            {
                // filter the book that are not deleted and belongs to the current category
                category.Books=category.Books.Where(b=>b.IsDeleted==false).Take(3).ToList();
            }

            return new CategoryViewModel
            {
                CategoryList = categories,   // return the filtered categories with books
                NewCategory = new Category()  // Initialize newCategory
            };
        }

        public Category AddCategory(Category data)
        {
            _context.Categories.Add(data);
            _context.SaveChanges();
            return data;
        }

        public async Task<bool> DeleteCategory(int id)
        {
            var checkCategory= await _context.Categories.Where(c=>(bool)!c.IsDeleted).FirstOrDefaultAsync(c=>c.Id==id);
            if(checkCategory==null)
            {
                return false;
            }
            checkCategory.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Category> GetCategoryById(int id)
        {
            try
            {
                return await _context.Categories.Where(c => !c.IsDeleted && c.Id == id).FirstOrDefaultAsync();
            }
            catch(Exception ex)
            {
                throw new Exception("Something went wrong while fetching the category.", ex);
            }
        }


        public async Task<Category> UpdateCategory(Category category)
        {
            var checkCategory=await _context.Categories
                .Where(c=>(bool)!c.IsDeleted)
                .FirstOrDefaultAsync(s=>s.Id==category.Id);

            if(checkCategory==null)
            {
                throw new InvalidOperationException("Category not found or has been deleted:");
            }
            checkCategory.Name=category.Name;
            await _context.SaveChangesAsync();
            return checkCategory;
        }

        public List<CategoryClassifyViewModel> GetAllCategoriesClassified()
        {
            return _context.Books.Where(b=>b.IsDeleted==false).GroupBy(b=>b.Category.Name)
                .Select(s=> new CategoryClassifyViewModel
                { 
                    CategoryName=s.Key,
                    Books=s.ToList()
                }).ToList();
        }

    }
}
