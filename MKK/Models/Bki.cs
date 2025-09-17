using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("bki", Schema = "mikro")]
public partial class Bki
{
    [Key]
    [Column("bki_id")]
    public int BkiId { get; set; }

    [Column("rating")]
    public int Rating { get; set; }

    [Column("bki_status_id")]
    public int? BkiStatusId { get; set; } 

    [Column("report_date")]
    public DateOnly ReportDate { get; set; }

    [ForeignKey("BkiStatusId")]
    [InverseProperty("Bkis")]
    public virtual BkiStatus? BkiStatus { get; set; } 

    [InverseProperty("Bki")]
    public virtual ICollection<Borrower> Borrowers { get; set; } = new List<Borrower>();
}
