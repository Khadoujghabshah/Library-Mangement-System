using Bibliotek.Models;

namespace Bibliotek.DTOs
{
    public class Bookstatus
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public int Quantity { get; set; }
        public int BorrowedCount { get; set; }
        public int AvailableCount { get; set; }
        public bool IsAvailable { get; set; }
       
    }
}
