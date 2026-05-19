namespace APIFinancialContol.Models
{
    public class UserRequest
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public string Login { get; set; }
        public string Token { get; set; }
    }
}
