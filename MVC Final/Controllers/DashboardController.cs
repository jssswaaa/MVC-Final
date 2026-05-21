using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;
using System.Linq;

namespace MVC_Final.Controllers
{
    public class DashboardController : Controller
    {
        private readonly StudentRepository _students = new StudentRepository();
        private readonly CourseRepository _courses = new CourseRepository();
        private readonly AssessmentRepository _assess = new AssessmentRepository();

        public ActionResult Index()
        {
            var vm = new DashboardVm
            {
                TotalStudents = _students.CountActive(),
                TotalCourses = _courses.CountActive(),
                Students = _students.GetAllStudents(),
                Courses = _courses.GetAllForManagement(),
                RecentAssessments = _assess.GetAllAssessmentsReport().Take(5).ToList()
            };
            return View(vm);
        }
    }
}
