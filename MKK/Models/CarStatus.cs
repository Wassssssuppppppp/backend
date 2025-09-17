using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MKK.Models;

[Table("car_status", Schema = "mikro")]
public partial class CarStatus
{
    [Key]
    [Column("car_status_id")]
    public int CarStatusId { get; set; }

    [Column("status_name")]
    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("CarStatus")]
    public virtual ICollection<CarRegistry> CarRegistries { get; set; } = new List<CarRegistry>();
}
