namespace MKK.DTOs
{
    public class CarRegistryDto
    {
        public int CarId { get; set; }
        public string Model { get; set; }
        public string VinCode { get; set; }
        public int YearOfProduction { get; set; }
        public decimal Cost { get; set; }
        public int AppraiserId { get; set; }
        public int CarStatusId { get; set; }
        public string? BorrowerFio { get; set; }
        public AppraiserDto Appraiser { get; set; }
        public CarStatusDto CarStatus { get; set; }
        public List<LoanApplicationDto> LoanApplications { get; set; }
    }

    public class AppraiserDto
    {
        public int AppraiserId { get; set; }
        public string Fio { get; set; }
        public string Phone { get; set; }
    }

    public class CarStatusDto
    {
        public int CarStatusId { get; set; }
        public string StatusName { get; set; }
    }

    public class LoanApplicationDto
    {
        public int LoanId { get; set; }
        public decimal LoanAmount { get; set; }
        public int BorrowerId { get; set; }
    }
}
