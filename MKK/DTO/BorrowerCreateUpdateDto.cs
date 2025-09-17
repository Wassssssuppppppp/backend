using System.ComponentModel.DataAnnotations;

namespace MKK.DTOs
{
    public class BorrowerCreateUpdateDto
    {
        public int? BorrowerId { get; set; }  
        public string Fio { get; set; } = null!;
        public string? Phone { get; set; }
        public string PassportDetails { get; set; } = null!;
        public int? BkiId { get; set; }
    }

}

