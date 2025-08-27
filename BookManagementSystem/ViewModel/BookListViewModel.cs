using BookManagementSystem.Models;

namespace BookManagementSystem.ViewModel
{
    public class BookListViewModel
    {
        public List<Book> Books { get; set; }
        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }
    }
}
