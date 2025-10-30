using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Services
{
    public interface IBorrowService
    {
        IEnumerable<BorrowTransaction> GetAllTransactions();
        bool BorrowBook(int memberId, int bookId, out string message);
        bool ReturnBook(int transactionId, out string message);
    }
}