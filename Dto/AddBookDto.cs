namespace LibraryManagementSystem.Dto
{
    public class AddBookDto
    {
        public string BookName { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }
        public string CategoryName { get; set; }

        public IFormFile Image { get; set; }
    }
}
