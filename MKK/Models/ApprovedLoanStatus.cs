using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("approved_loan_status", Schema = "mikro")]
public partial class ApprovedLoanStatus
{
    [Key]
    [Column("approved_loan_status_id")]
    public int ApprovedLoanStatusId { get; set; }

    [Column("status_name")]
    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("ApprovedLoanStatus")]
    public virtual ICollection<ApprovedLoan> ApprovedLoans { get; set; } = new List<ApprovedLoan>();
}
