using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication4.Models;
using WebApplication4.Services;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication4.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _books;
        private readonly IMemberService _members;
        private readonly IBorrowService _borrow;

        public IndexModel(IBookService books, IMemberService members, IBorrowService borrow)
        {
            _books = books; _members = members; _borrow = borrow;
        }

        public IEnumerable<Book> Borrowed { get; set; } = new List<Book>();
        public IEnumerable<Book> Available { get; set; } = new List<Book>();
        public IEnumerable<Member> Members { get; set; } = new List<Member>();
        private IEnumerable<BorrowTransaction> Transactions => _borrow.GetAllTransactions();

        public void OnGet()
        {
            var all = _books.GetAll().ToList();
            Borrowed = all.Where(b => b.IsBorrowed);
            Available = all.Where(b => !b.IsBorrowed);
            Members = _members.GetAll();
        }

        public IEnumerable<Book> BooksBorrowedByMember(int memberId)
        {
            var bookIds = Transactions.Where(t => t.MemberId == memberId && t.ReturnedAt == null).Select(t => t.BookId);
            return _books.GetAll().Where(b => bookIds.Contains(b.Id));
        }
    }
}