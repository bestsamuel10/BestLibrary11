using System.Collections.Generic;
using System.Linq;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly List<BorrowTransaction> _tx = new();
        private int _nextId = 1;

        public IEnumerable<BorrowTransaction> GetAll() => _tx.ToList();

        public BorrowTransaction Add(BorrowTransaction tx)
        {
            tx.Id = _nextId++;
            _tx.Add(tx);
            return tx;
        }

        public void Update(BorrowTransaction tx)
        {
            var idx = _tx.FindIndex(t => t.Id == tx.Id);
            if (idx >= 0) _tx[idx] = tx;
        }
    }
}