using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("payments", Schema = "mikro")]
public partial class Payment
{
    [Key]
    [Column("payment_id")]
    public int PaymentId { get; set; }

    [Column("loan_id")]
    public int LoanId { get; set; }

    [Column("payment_amount")]
    [Precision(10, 2)]
    public decimal PaymentAmount { get; set; }

    [Column("payment_date")]
    public DateOnly PaymentDate { get; set; }

    [ForeignKey("LoanId")]
    [InverseProperty("Payments")]
    public virtual ApprovedLoan Loan { get; set; } = null!;
}
