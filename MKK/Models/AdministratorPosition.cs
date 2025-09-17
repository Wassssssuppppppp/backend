using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("administrator_positions", Schema = "mikro")]
    public class AdministratorPosition
    {
        [Key]
        [Column("position_id")]
        public int PositionId { get; set; }

        [Required]
        [Column("position_name")]
        [MaxLength(100)]
        public string PositionName { get; set; } = null!;
    }
}
