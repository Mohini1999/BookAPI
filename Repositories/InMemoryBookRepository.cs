using BookAPI.Models;

namespace BookAPI.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> _books = new List<Book>();

        public void Add(Book book) => _books.Add(book);

        public void Update(Book book)
        {
            var existing = _books.FirstOrDefault(b => b.Id == book.Id);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Price = book.Price;
            }
        }

        public void Delete(int id) => _books.RemoveAll(b => b.Id == id);

        public Book Get(int id) => _books.FirstOrDefault(b => b.Id == id);

        public IEnumerable<Book> GetAll() => _books;
    }
}
