using System;

namespace MVC_Final.Models.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ORNumber { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Remarks { get; set; }
    }
}
