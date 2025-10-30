using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;

namespace WebApplication4.Pages.Members
{
    public class IndexModel : PageModel
    {
        private readonly IMemberService _members;
        public IEnumerable<Member> Members { get; set; } = new List<Member>();

        public IndexModel(IMemberService members) => _members = members;

        public void OnGet()
        {
            Members = _members.GetAll();
        }
    }
}