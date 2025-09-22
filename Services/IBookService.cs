using BookAPI.Models;
using System.Collections.Generic;

namespace BookAPI.Services
{
    public interface IBookService
    {
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
        Book GetBook(int id);
        IEnumerable<Book> GetAllBooks();
    }
}
