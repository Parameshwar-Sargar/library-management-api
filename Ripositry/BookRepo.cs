using LibraryManagementSystem.Data;
using LibraryManagementSystem.Entity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Ripositry
{
    public class BookRepo
    {
        private readonly AppDbContext _context;

        public BookRepo(AppDbContext context)
        {
            _context = context;
        }

        // ADD BOOK
        public async Task AddBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        // GET ALL BOOKS
        public List<Book> GetAllBooks()
        {
            return _context.Books
                .Include(b => b.Category) 
                .ToList();
        }

        // Delete Books
        public async Task DeleteBook(Book book)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateBook(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }


        public async Task<Book> GetBookById(int id)
        {
            return await _context.Books.FindAsync(id);
        }


    }
}