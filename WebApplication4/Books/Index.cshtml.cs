using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;
using System.Collections.Generic;

namespace WebApplication4.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _books;
        public IEnumerable<Book> Books { get; set; } = new List<Book>();

        public IndexModel(IBookService books) => _books = books;

        public void OnGet()
        {
            Books = _books.GetAll();
        }
    }
}