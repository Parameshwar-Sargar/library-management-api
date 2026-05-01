using LibraryManagementSystem.Data;
using LibraryManagementSystem.Entity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Ripositry
{
    public class UserRepo
    {
        private readonly AppDbContext _context;

        public UserRepo(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task AddUser(SignUp user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<SignUp> GetUserByEmail(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.MailId == email);
        }
    }
}