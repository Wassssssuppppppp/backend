namespace MKK.DTO
{
    public class AssistantDto
    {
        public int AssistantId { get; set; }
        public string Fio { get; set; } = null!;
        public string? Phone { get; set; }
        public int? UserId { get; set; }
        public int? PositionId { get; set; }
        public string? PositionName { get; set; }
    }
}
