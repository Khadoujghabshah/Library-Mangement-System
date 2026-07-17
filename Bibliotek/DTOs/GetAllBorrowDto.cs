namespace Bibliotek.DTOs
{
    public class GetAllBorrowDto
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? ReturDate { get; set; }
       
        public int DaysLeft { get; set; }
    }
}
