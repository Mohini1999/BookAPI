using BookAPI.Models;
using BookAPI.Repositories;

namespace BookAPI.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public void AddBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Title cannot be empty.");
            if (string.IsNullOrWhiteSpace(book.Author))
                throw new ArgumentException("Author cannot be empty.");
            if (book.Price < 0)
                throw new ArgumentException("Price cannot be negative.");

            _repository.Add(book);
        }

        public void UpdateBook(Book book)
        {
            var existing = _repository.Get(book.Id);
            if (existing != null)
            {
                // फक्त non-null किंवा non-default field update करणे
                if (!string.IsNullOrEmpty(book.Title))
                    existing.Title = book.Title;

                if (!string.IsNullOrEmpty(book.Author))
                    existing.Author = book.Author;

                if (book.Price > 0)
                    existing.Price = book.Price;

                _repository.Update(existing); // Repository ला existing object पाठवणे
            }
        }

        public void DeleteBook(int id)
        {
            _repository.Delete(id);
        }

        public Book GetBook(int id)
        {
            return _repository.Get(id);
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _repository.GetAll();
        }
    }
}


