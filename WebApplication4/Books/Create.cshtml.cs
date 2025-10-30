using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;

namespace WebApplication4.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly IBookService _books;
        [BindProperty]
        public Book Book { get; set; } = new();

        public CreateModel(IBookService books) => _books = books;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            _books.Create(Book);
            return RedirectToPage("/Books/Index");
        }
    }
}