namespace Bibliotek.DTOs
{
    public class GetUserBorrowDto
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; }
        public bool IsReturned { get; set; }
        public int DaysLeft { get; set; }

    }
}
