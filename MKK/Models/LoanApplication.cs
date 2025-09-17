using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MKK.Models
{
    [Table("loan_applications", Schema = "mikro")]
    public class LoanApplication
    {
        [Key]
        [Column("loan_id")]
        public int LoanId { get; set; }

        [Column("loan_amount")]
        public decimal LoanAmount { get; set; }

        [Column("submission_date")]
        public DateTime SubmissionDate { get; set; }

        [Column("borrower_id")]
        public int BorrowerId { get; set; }

        [Column("loan_terms_id")]
        public int LoanTermsId { get; set; }

        [Column("car_id")]
        public int CarId { get; set; }

        [Column("administrator_id")]
        public int AdministratorId { get; set; }

        [Column("assistant_id")]
        public int AssistantId { get; set; }

        [Column("loan_application_status_id")]
        public int LoanApplicationStatusId { get; set; }

        [ForeignKey("BorrowerId")]
        public Borrower Borrower { get; set; }

        [ForeignKey("LoanTermsId")]
        public LoanTerms LoanTerms { get; set; }

        [ForeignKey("CarId")]
        public CarRegistry Car { get; set; }

        [ForeignKey("LoanApplicationStatusId")]
        public LoanApplicationStatus LoanApplicationStatus { get; set; }

        [ForeignKey("AdministratorId")]
        public Administrator Administrator { get; set; }

        [ForeignKey("AssistantId")]
        public Assistant Assistant { get; set; }

        public ApprovedLoan? ApprovedLoan { get; set; }

        public Rejection? Rejection { get; set; }
    }
}
