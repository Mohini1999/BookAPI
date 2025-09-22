using BookAPI.Models;
using BookAPI.Validators;

namespace BookAPI.Repositories
{
    public class BookValidator : IBookValidator
    {
        public void Validate(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");

            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(book.Author))
                throw new ArgumentException("Author cannot be empty.");

            if (book.Price < 0)
                throw new ArgumentException("Price cannot be negative.");
        }
    }
}
