using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("administrators", Schema = "mikro")]
    public class Administrator
    {
        [Key]
        [Column("administrator_id")]
        public int AdministratorId { get; set; }

        [Column("fio")]
        public string Fio { get; set; } = null!;

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("position_id")]
        public int? PositionId { get; set; }

        [ForeignKey(nameof(PositionId))]
        public virtual AdministratorPosition? Position { get; set; }
    }
}
