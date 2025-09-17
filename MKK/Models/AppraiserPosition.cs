using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("appraiser_positions", Schema = "mikro")]
    public class AppraiserPosition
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
