using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;

namespace WebApplication4.Pages.Members
{
    public class CreateModel : PageModel
    {
        private readonly IMemberService _members;
        [BindProperty]
        public Member Member { get; set; } = new();

        public CreateModel(IMemberService members) => _members = members;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            _members.Create(Member);
            return RedirectToPage("/Members/Index");
        }
    }
}