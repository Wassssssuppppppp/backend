    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.EntityFrameworkCore;

    namespace MKK.Models;

    [Table("car_registry", Schema = "mikro")]
    public partial class CarRegistry
    {
        [Key]
        [Column("car_id")]
        public int CarId { get; set; }

        [Column("model")]
        [StringLength(50)]
        public string Model { get; set; } = null!;

        [Column("vin_code")]
        [StringLength(17)]
        public string VinCode { get; set; } = null!;


        [Column("year_of_production")]
        public int YearOfProduction { get; set; }

        [Column("cost")]
        [Precision(10, 2)]
        public decimal Cost { get; set; }

        [Column("appraiser_id")]
        public int AppraiserId { get; set; }

        [Column("car_status_id")]
        public int? CarStatusId { get; set; }

        [ForeignKey("AppraiserId")]
        [InverseProperty("CarRegistries")]
        public virtual Appraiser Appraiser { get; set; } = null!;

        [ForeignKey("CarStatusId")]
        [InverseProperty("CarRegistries")]
        public virtual CarStatus? CarStatus { get; set; }


        [InverseProperty("Car")]
        public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
    }
