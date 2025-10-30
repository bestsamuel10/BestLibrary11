using System;
using WebApplication4.Models;
using WebApplication4.Repositories;

namespace WebApplication4.Data
{
    public class DataSeeder
    {
        private readonly IBookRepository _books;
        private readonly IMemberRepository _members;

        public DataSeeder(IBookRepository books, IMemberRepository members)
        {
            _books = books;
            _members = members;
        }

        public void Seed()
        {
            if (_books.GetAll().Any() || _members.GetAll().Any()) return;

            _books.Add(new Book { Title = "Clean Code", Author = "Robert C. Martin" });
            _books.Add(new Book { Title = "Design Patterns", Author = "Erich Gamma et al." });
            _books.Add(new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt" });

            _members.Add(new Member { Name = "Alice Johnson", Email = "alice@example.com" });
            _members.Add(new Member { Name = "Bob Smith", Email = "bob@example.com" });
        }
    }
}