public class CreateFullLoanApplicationDto
{
    // Заёмщик
    public string BorrowerFio { get; set; }
    public string BorrowerPhone { get; set; }
    public string BorrowerPassportDetails { get; set; }

    // Автомобиль
    public string CarModel { get; set; }
    public int CarYearOfProduction { get; set; }
    public string CarVinCode { get; set; }

    // Условия займа
    public decimal LoanAmount { get; set; }
    public int LoanTermMonths { get; set; }
    public decimal InterestRate { get; set; }
}
