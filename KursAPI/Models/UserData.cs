namespace KursAPI.Models
{
    public class UserData
    {
        public int UserId { get; set; }
        public required string Email { get; set; }
        public required string PassWord { get; set; }
    }
}
