using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("rejections_status", Schema = "mikro")]
    public class RejectionStatus
    {
        [Key]
        [Column("rejection_status_id")]
        public int RejectionStatusId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("status_name")]
        public string StatusName { get; set; } = null!;
    }
}
