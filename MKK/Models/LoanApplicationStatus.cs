using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("loan_application_status", Schema = "mikro")]
public partial class LoanApplicationStatus
{
    [Key]
    [Column("loan_application_status_id")]
    public int LoanApplicationStatusId { get; set; }

    [Column("status_name")]
    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("LoanApplicationStatus")]
    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
