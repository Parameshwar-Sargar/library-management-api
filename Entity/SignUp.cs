using LibraryManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Entity
{
    public class SignUp
    {
        [Key]
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;
        public string MailId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }
    }
}