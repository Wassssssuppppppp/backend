namespace MKK.DTO
{
    public class AppraiserDto
    {
        public int AppraiserId { get; set; }
        public string Fio { get; set; } = null!;
        public string? Phone { get; set; }
        public int? UserId { get; set; }
        public int? PositionId { get; set; }
        public string? PositionName { get; set; }
    }

    public class AppraiserPositionDto
    {
        public int PositionId { get; set; }
        public string PositionName { get; set; } = null!;
    }
}
