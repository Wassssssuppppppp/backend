using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("loan_terms", Schema = "mikro")]
    public class LoanTerms
    {
        [Key]
        [Column("loan_terms_id")]
        public int LoanTermsId { get; set; }

        [Column("interest_rate")]
        public decimal InterestRate { get; set; }

        [Column("loan_term")]
        public int LoanTerm { get; set; }

        [InverseProperty("LoanTerms")]
        public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
    }
}
