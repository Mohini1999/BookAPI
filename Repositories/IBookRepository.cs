using BookAPI.Models;
using System.Collections.Generic;

namespace BookAPI.Repositories
{
    public interface IBookRepository
    {
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
        Book Get(int id);
        IEnumerable<Book> GetAll();
    }
}

