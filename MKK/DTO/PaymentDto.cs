using System;

namespace MKK.Models
{
    public class PaymentDto
    {
        public string BorrowerFio { get; set; }  // ФИО заемщика
        public decimal PaymentAmount { get; set; } // Сумма платежа
        public DateTime PaymentDate { get; set; } // Дата платежа
        public string LoanId { get; set; } // Идентификатор займа
    }
}
 