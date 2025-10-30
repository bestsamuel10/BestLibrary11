using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        Book Add(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}