namespace LibraryManagementSystem.Dto
{
    public class UpdateBookDto
    {
        public int BookId { get; set; }

        public string BookName { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }
        public string CategoryName { get; set; }
    }
}

