namespace Bibliotek.DTOs
{
    public class CreateBookDto
    {
       
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public DateTime PublishTime { get; set; }
        public int Quantity { get; set; }
        public IFormFile Image { get; set; }
    }
}
