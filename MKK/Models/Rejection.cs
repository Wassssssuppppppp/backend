using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("rejections", Schema = "mikro")]
    public class Rejection
    {
        [Key]
        [Column("loan_id")]
        public int LoanId { get; set; }

        [Column("rejection_status_id")]
        public int? RejectionStatusId { get; set; }

        [Required]
        [Column("rejection_date")]
        public DateTime RejectionDate { get; set; }

        public RejectionStatus? RejectionStatus { get; set; }

        [ForeignKey("LoanId")]
        public LoanApplication LoanApplication { get; set; } = null!;
    }
}
