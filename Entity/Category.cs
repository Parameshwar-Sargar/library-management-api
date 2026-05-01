using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Entity
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TotalBooks { get; set; }

        public List<Book> Books { get; set; }
    }
}
