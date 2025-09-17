    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace MKK.Models
    {
        [Table("appraisers", Schema = "mikro")]
        public class Appraiser
        {
            [Key]
            [Column("appraiser_id")]
            public int AppraiserId { get; set; }

            [Required]
            [Column("fio")]
            [MaxLength(100)]
            public string Fio { get; set; } = null!;

            [Column("phone")]
            [MaxLength(20)]
            public string? Phone { get; set; }

            [Column("user_id")]
            public int? UserId { get; set; }

            [Column("position_id")]
            public int? PositionId { get; set; }

            [ForeignKey(nameof(PositionId))]
            public AppraiserPosition? Position { get; set; }

            [InverseProperty("Appraiser")]
            public virtual ICollection<CarRegistry> CarRegistries { get; set; } = new List<CarRegistry>();
        }
    }
