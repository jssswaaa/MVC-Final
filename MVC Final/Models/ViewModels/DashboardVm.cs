using System.Collections.Generic;
using MVC_Final.Models.Entities;

namespace MVC_Final.Models.ViewModels
{
    public class DashboardVm
    {
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }

        // Live data for panels
        public List<Student> Students { get; set; }
        public List<Course> Courses { get; set; }
        public List<AssessmentReportVm> RecentAssessments { get; set; }
    }
}
