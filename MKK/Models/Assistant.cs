using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("assistants", Schema = "mikro")]
    public class Assistant
    {
        [Key]
        [Column("assistant_id")]
        public int AssistantId { get; set; }

        [Column("fio")]
        [Required]
        [MaxLength(150)]
        public string Fio { get; set; } = null!;

        [Column("phone")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Column("position_id")]
        public int? PositionId { get; set; }

        [ForeignKey(nameof(PositionId))]
        public Position? Position { get; set; }
    }
}
