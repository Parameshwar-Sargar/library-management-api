




using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Entity
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        public string BookName { get; set; }

        public string Author { get; set; }

        public int Quantity { get; set; }

        public string ImageUrl { get; set; }


        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
    }
}