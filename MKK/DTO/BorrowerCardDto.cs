namespace MKK.DTOs
{
    public class BorrowerDto
    {
        public int BorrowerId { get; set; }
        public string? Fio { get; set; }
        public string? PassportDetails { get; set; }
        public string? Phone { get; set; }
        public int BkiId { get; set; }



        public string BkiStatus { get; set; } = "—";  
        public bool HasLoan { get; set; }
        public string CollateralCarModel { get; set; } = "—";
    }
}
