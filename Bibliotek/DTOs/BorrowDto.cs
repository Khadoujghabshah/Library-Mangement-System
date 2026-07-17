using Bibliotek.Models;

namespace Bibliotek.DTOs
{
    public class BorrowDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
    
        public string Title { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public int UserId { get; set; }
        public bool IsReturned { get; set; }
       
        
    }
}
