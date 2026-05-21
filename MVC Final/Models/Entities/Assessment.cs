using System;

namespace MVC_Final.Models.Entities
{
    public class Assessment
    {
        public int AssessmentId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public string TermCode { get; set; }
        public decimal TotalAssessed { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string Notes { get; set; }
    }
}
