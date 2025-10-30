using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();
        private int _nextId = 1;

        public IEnumerable<Book> GetAll() => _books.ToList();

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public Book Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
            return book;
        }

        public void Update(Book book)
        {
            var idx = _books.FindIndex(b => b.Id == book.Id);
            if (idx >= 0) _books[idx] = book;
        }

        public void Delete(int id)
        {
            var b = GetById(id);
            if (b != null) _books.Remove(b);
        }
    }
}