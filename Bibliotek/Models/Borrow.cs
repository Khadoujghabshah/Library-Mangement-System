namespace Bibliotek.Models
{
    public class Borrow
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime BorrowDate { get; set; }= DateTime.Now;
        public DateTime DueDate { get; set; }
        public DateTime? ReturDate { get; set; }
       
        public bool IsReturned { get; set; }
        
    }
}
