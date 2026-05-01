using LibraryManagementSystem.Dto;

namespace LibraryManagementSystem.Services
{
    public interface IBookService
    {
        Task<string> AddBook(AddBookDto dto);
        List<object> GetBooks();

        Task<string> UpdateBook(UpdateBookDto dto);

        Task<string> DeleteBook(DeleteBookDto dto);
    }
}
