using BookAPI.Models;

namespace BookAPI.Validators
{
    public interface IBookValidator
    {
        void Validate(Book book);
    }

    
}
