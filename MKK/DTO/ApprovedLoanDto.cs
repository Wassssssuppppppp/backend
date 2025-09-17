namespace MKK.Models
{
    public class ApprovedLoanDto
    {
        public string BorrowerFio { get; set; }
        public int LoanTerm { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime ApprovalDate { get; set; }
        public decimal LoanAmount { get; set; }
        public string ApprovedLoanStatus { get; set; }
    }
}
