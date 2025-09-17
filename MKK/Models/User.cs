using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("users", Schema = "mikro")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("login")]
        public string Login { get; set; } = null!;

        [Required]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = null!;

        [Required]
        [Column("role")]
        public string Role { get; set; } = null!;

        [Column("profile_id")]
        public int ProfileId { get; set; } // Сделай не nullable, раз в БД NOT NULL
    }
}
