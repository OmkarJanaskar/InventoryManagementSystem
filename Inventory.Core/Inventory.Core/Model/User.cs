using System.ComponentModel.DataAnnotations;

namespace Inventory.Core.Model
{
    public class User
    {
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; } = null!;

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = null!;

        // store password hash (never store plain passwords)
        [Required]
        public string Password { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
