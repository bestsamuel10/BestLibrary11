using WebApplication4.Models;
using WebApplication4.Repositories;

using System.Collections.Generic;

namespace WebApplication4.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo) => _repo = repo;

        public IEnumerable<Book> GetAll() => _repo.GetAll();

        public Book? GetById(int id) => _repo.GetById(id);

        public Book Create(Book book) => _repo.Add(book);

        public void Update(Book book) => _repo.Update(book);

        public void Delete(int id) => _repo.Delete(id);
    }
}