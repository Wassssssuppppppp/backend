using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("admin_credentials", Schema = "mikro")]
    public class AdminCredentials
    {
        [Key]
        [Column("administrator_id")]
        public int AdministratorId { get; set; }

        [Column("login")]
        [StringLength(50)]
        public string Login { get; set; }

        [Column("password_hash")]
        [StringLength(255)]
        public string PasswordHash { get; set; }
        public virtual Administrator Administrator { get; set; }
    }
}
