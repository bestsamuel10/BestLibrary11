using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication4.Models;
using WebApplication4.Services;

using System.Collections.Generic;
using System.Linq;

namespace WebApplication4.Pages.Borrow
{
    public class IndexModel : PageModel
    {
        private readonly IMemberService _members;
        private readonly IBookService _books;
        private readonly IBorrowService _borrow;

        public IndexModel(IMemberService members, IBookService books, IBorrowService borrow)
        {
            _members = members; _books = books; _borrow = borrow;
        }

        public IEnumerable<BorrowTransaction> Transactions { get; set; } = new List<BorrowTransaction>();
        public IEnumerable<SelectListItem> MemberSelect { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> BookSelect { get; set; } = new List<SelectListItem>();
        [BindProperty] public int BorrowMemberId { get; set; }
        [BindProperty] public int BorrowBookId { get; set; }
        public string? Message { get; set; }

        public void OnGet()
        {
            Load();
        }

        private void Load()
        {
            Transactions = _borrow.GetAllTransactions();
            MemberSelect = _members.GetAll().Select(m => new SelectListItem(m.Name, m.Id.ToString()));
            BookSelect = _books.GetAll().Where(b => !b.IsBorrowed).Select(b => new SelectListItem($"{b.Title} - {b.Author}", b.Id.ToString()));
        }

        public IActionResult OnPostBorrow()
        {
            if (_borrow.BorrowBook(BorrowMemberId, BorrowBookId, out var msg))
            {
                Message = msg;
            }
            else
            {
                Message = msg;
            }
            Load();
            return Page();
        }

        public IActionResult OnPostReturn(int transactionId)
        {
            if (_borrow.ReturnBook(transactionId, out var msg))
            {
                Message = msg;
            }
            else
            {
                Message = msg;
            }
            Load();
            return Page();
        }

        public Book? BookById(int id) => _books.GetById(id);
        public Member? MemberById(int id) => _members.GetById(id);
    }
}