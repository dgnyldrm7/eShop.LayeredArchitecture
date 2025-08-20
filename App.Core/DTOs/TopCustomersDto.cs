namespace App.Core.DTOs
{
    public class TopCustomersDto
    {
        public string UserId { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int OrderCount { get; set; }
    }
}
