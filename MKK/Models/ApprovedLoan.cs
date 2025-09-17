using Microsoft.EntityFrameworkCore;
using MKK.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public partial class ApprovedLoan
{
    [Key]
    [Column("loan_id")]
    public int LoanId { get; set; }

    [Column("loan_amount")]
    [Precision(10, 2)]
    public decimal LoanAmount { get; set; }

    [Column("approved_loan_status_id")]
    public int ApprovedLoanStatusId { get; set; }

    [Column("approval_date")]
    public DateTime ApprovalDate { get; set; }

    [ForeignKey("ApprovedLoanStatusId")]
    [InverseProperty("ApprovedLoans")]
    public virtual ApprovedLoanStatus ApprovedLoanStatus { get; set; } = null!;

    [ForeignKey("LoanId")]
    [InverseProperty("ApprovedLoan")]
    public virtual LoanApplication Loan { get; set; } = null!;

    [InverseProperty("Loan")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>(); 
}
