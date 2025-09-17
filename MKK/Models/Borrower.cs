using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("borrowers", Schema = "mikro")]
public partial class Borrower
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("borrower_id")]
    public int BorrowerId { get; set; }

    [Column("fio")]
    [StringLength(50)]
    public string Fio { get; set; } = null!;

    [Column("phone")]
    [StringLength(15)]
    public string? Phone { get; set; }

    [Column("passport_details")]
    [StringLength(50)]
    public string PassportDetails { get; set; } = null!;

    [Column("bki_id")]
    public int BkiId { get; set; }

    [ForeignKey("BkiId")]
    [InverseProperty("Borrowers")]
    public virtual Bki Bki { get; set; } = null!;


    [InverseProperty("Borrower")]
    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
