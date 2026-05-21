using System;
using System.Collections.Generic;

namespace MVC_Final.Models.ViewModels
{
    public class AssessmentReportVm
    {
        public int AssessmentId { get; set; }
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public string CourseCode { get; set; }
        public string YearLabel { get; set; }
        public string TermCode { get; set; }
        public decimal TotalAssessed { get; set; }
        public DateTime AssessmentDate { get; set; }
    }
}
