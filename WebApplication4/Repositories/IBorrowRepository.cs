using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public interface IBorrowRepository
    {
        IEnumerable<BorrowTransaction> GetAll();
        BorrowTransaction Add(BorrowTransaction tx);
        void Update(BorrowTransaction tx);
    }
}