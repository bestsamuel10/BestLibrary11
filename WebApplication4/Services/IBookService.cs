using System.Collections.Generic;
using WebApplication4.Models;

namespace WebApplication4.Services
{
    public interface IBookService
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        Book Create(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}