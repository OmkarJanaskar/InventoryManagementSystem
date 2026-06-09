namespace Inventory.Core.Model
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = null!;
        public string JwtId { get; set; } = null!;      // link to JWT jti
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool Used { get; set; } = false;
        public bool Revoked { get; set; } = false;

        // navigation
        public User? User { get; set; }

    }
}
