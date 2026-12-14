using System.ComponentModel.DataAnnotations;

namespace BoardGameLoungeHub.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username wajib diisi.")]
        [StringLength(30, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama tampilan wajib diisi.")]
        [StringLength(50)]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi.")]
        [MinLength(4, ErrorMessage = "Password minimal 4 karakter.")]
        public string Password { get; set; } = string.Empty;

        // Role: "User" (Member), "DM", atau "Admin"
        [Required]
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}