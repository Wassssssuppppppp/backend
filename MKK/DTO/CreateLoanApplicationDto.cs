namespace MKK.DTO
{
    public class CreateLoanApplicationDto
    {
        public int BorrowerId { get; set; }
        public int LoanTermsId { get; set; }
        public int CarId { get; set; }
        public decimal LoanAmount { get; set; }
        public int LoanApplicationStatusId { get; set; } 
    }
}
