namespace Bibliotek.Models
{
    public class EmailVerification
    {
        public int Id { get; set; }
        public int UserId  { get; set; }
        public User User { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }

    }
}
