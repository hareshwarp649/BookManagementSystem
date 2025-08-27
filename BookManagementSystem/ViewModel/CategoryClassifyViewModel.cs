using BookManagementSystem.Models;

namespace BookManagementSystem.ViewModel
{
    public class CategoryClassifyViewModel
    {
        public required string CategoryName { get; set; }

        public List<Book> Books { get; set; }
    }
}
