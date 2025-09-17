using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("bki_status", Schema = "mikro")]
public partial class BkiStatus
{
    [Key]
    [Column("bki_status_id")]
    public int BkiStatusId { get; set; }

    [Column("status_name")]
    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("BkiStatus")]
    public virtual ICollection<Bki> Bkis { get; set; } = new List<Bki>();
}
