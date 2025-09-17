namespace MKK.DTO
{
    public class LoanApplicationDto
    {
        public int LoanId { get; set; }
        public decimal LoanAmount { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string BorrowerFio { get; set; }
        public string CarModel { get; set; }
        public string StatusName { get; set; }
        public int LoanTerm { get; set; }
        public decimal InterestRate { get; set; }
    }
}
