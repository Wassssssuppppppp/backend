namespace MKK.DTO
{
    public class AdministratorDto
    {
        public int AdministratorId { get; set; }
        public string Fio { get; set; } = null!;
        public string? Phone { get; set; }
        public int? PositionId { get; set; }
        public string? PositionName { get; set; }
    }
}
