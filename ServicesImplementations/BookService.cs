using LibraryManagementSystem.Data;
using LibraryManagementSystem.Dto;
using LibraryManagementSystem.Entity;
using LibraryManagementSystem.Ripositry;
using LibraryManagementSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.ServicesImplementations
{
    public class BookService : IBookService
    {
        private readonly BookRepo _repo;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BookService(BookRepo repo, AppDbContext context, IWebHostEnvironment env)
        {
            _repo = repo;
            _context = context;
            _env = env;
        }

        // 🔥 ADD BOOK
        public async Task<string> AddBook(AddBookDto dto)
        {
            // 1. Check category
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryName.ToLower() == dto.CategoryName.ToLower());

            if (category == null)
            {
                category = new Category
                {
                    CategoryName = dto.CategoryName,
                    TotalBooks = dto.Quantity
                };

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }
            else
            {
                category.TotalBooks += dto.Quantity;
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
            }

            // 2. Check if same book already exists
            var existingBook = await _context.Books
                .FirstOrDefaultAsync(x =>
                    x.BookName.ToLower() == dto.BookName.ToLower() &&
                    x.Author.ToLower() == dto.Author.ToLower()
                );

            if (existingBook != null)
            {
                existingBook.Quantity += dto.Quantity;

                _context.Books.Update(existingBook);
                await _context.SaveChangesAsync();

                return "Book quantity updated";
            }

            // 3. Image save
            string imagePath = "";

            if (dto.Image != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                imagePath = "/images/" + fileName;
            }

            // 4. Save new book
            var book = new Book
            {
                BookName = dto.BookName,
                Author = dto.Author,
                Quantity = dto.Quantity,
                CategoryId = category.CategoryId,
                ImageUrl = imagePath
            };

            await _repo.AddBook(book);

            return "Book Added Successfully";
        }

        // 🔥 GET BOOKS
        public List<object> GetBooks()
        {
            var books = _repo.GetAllBooks();

            return books.Select(b => new
            {
                b.BookId,
                b.BookName,
                b.Author,
                b.Quantity,
                Category = b.Category.CategoryName,
                b.ImageUrl
            }).Cast<object>().ToList();
        }



        public async Task<string> DeleteBook(DeleteBookDto dto)
        {
            var book = await _repo.GetBookById(dto.BookId);

            if (book == null)
                return "Book not found";

            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == book.CategoryId);

            if (book.Quantity > dto.QuantityToRemove)
            {
                book.Quantity -= dto.QuantityToRemove;

                if (category != null)
                    category.TotalBooks -= dto.QuantityToRemove;

                await _repo.UpdateBook(book);
                await _context.SaveChangesAsync();

                return "Book quantity reduced";
            }
            else
            {
                if (category != null)
                    category.TotalBooks -= book.Quantity;

                await _repo.DeleteBook(book);
                await _context.SaveChangesAsync();

                return "Book removed completely";
            }
        }






        public async Task<string> UpdateBook(UpdateBookDto dto)
        {
            var book = await _repo.GetBookById(dto.BookId);

            if (book == null)
                return "Book not found";

            var oldCategory = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == book.CategoryId);

            var newCategory = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryName.ToLower() == dto.CategoryName.ToLower());

            if (newCategory == null)
            {
                newCategory = new Category
                {
                    CategoryName = dto.CategoryName,
                    TotalBooks = dto.Quantity
                };

                _context.Categories.Add(newCategory);
                await _context.SaveChangesAsync();
            }
            else
            {
                newCategory.TotalBooks += dto.Quantity;
            }

            if (oldCategory != null)
            {
                oldCategory.TotalBooks -= book.Quantity;
            }

            book.BookName = dto.BookName;
            book.Author = dto.Author;
            book.Quantity = dto.Quantity;
            book.CategoryId = newCategory.CategoryId;

            await _repo.UpdateBook(book);
            await _context.SaveChangesAsync();

            return "Book updated successfully";
        }

    }
}