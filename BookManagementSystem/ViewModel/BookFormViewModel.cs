using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookManagementSystem.ViewModel
{
    public class BookFormViewModel
    {
        public Book Book { get; set; }  

        public IEnumerable<SelectListItem> CategoryList { get; set; }
    }
}
