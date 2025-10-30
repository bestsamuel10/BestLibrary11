using WebApplication4.Models;
using WebApplication4.Repositories;

using System;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication4.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IMemberRepository _memberRepo;

        public BorrowService(IBorrowRepository borrowRepo, IBookRepository bookRepo, IMemberRepository memberRepo)
        {
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
        }

        public IEnumerable<BorrowTransaction> GetAllTransactions() => _borrowRepo.GetAll();

        public bool BorrowBook(int memberId, int bookId, out string message)
        {
            var member = _memberRepo.GetById(memberId);
            if (member == null) { message = "Member not found."; return false; }

            var book = _bookRepo.GetById(bookId);
            if (book == null) { message = "Book not found."; return false; }
            if (book.IsBorrowed) { message = "Book is already borrowed."; return false; }

            var tx = new BorrowTransaction { BookId = bookId, MemberId = memberId, BorrowedAt = DateTime.UtcNow };
            _borrowRepo.Add(tx);

            book.IsBorrowed = true;
            _bookRepo.Update(book);

            message = "Book borrowed successfully.";
            return true;
        }

        public bool ReturnBook(int transactionId, out string message)
        {
            var tx = _borrowRepo.GetAll().FirstOrDefault(t => t.Id == transactionId);
            if (tx == null) { message = "Transaction not found."; return false; }
            if (tx.ReturnedAt != null) { message = "Book already returned."; return false; }

            var book = _bookRepo.GetById(tx.BookId);
            if (book == null) { message = "Book not found."; return false; }

            tx.ReturnedAt = DateTime.UtcNow;
            _borrowRepo.Update(tx);

            book.IsBorrowed = false;
            _bookRepo.Update(book);

            message = "Book returned successfully.";
            return true;
        }
    }
}