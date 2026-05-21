using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;
using System.Linq;

namespace MVC_Final.Controllers
{
    public class ReportController : Controller
    {
        private readonly AssessmentRepository _repo = new AssessmentRepository();
        private readonly TransactionRepository _transactionRepo = new TransactionRepository();
        private readonly StudentRepository _studentRepo = new StudentRepository();

        // GET: Report/Assessment
        public ActionResult Assessment()
        {
            var model = _repo.GetAllAssessmentsReport();
            return View(model);
        }

        // GET: Report/StudentLedger
        public ActionResult StudentLedger(int? selectedStudentId)
        {
            var model = new StudentLedgerReportVm
            {
                StudentOptions = _studentRepo.GetAllStudents()
                    .Select(s => new SelectListItem
                    {
                        Value = s.StudentId.ToString(),
                        Text = $"{s.StudentNumber} - {s.LastName}, {s.FirstName}"
                    })
                    .ToList()
            };

            if (selectedStudentId.HasValue)
            {
                var student = _studentRepo.GetStudentById(selectedStudentId.Value);
                model.SelectedStudentId = selectedStudentId;
                model.StudentDetails = student;
                if (student != null)
                {
                    model.Entries = _transactionRepo.GetLedgerEntries(student.StudentId);
                    model.TotalBalance = _transactionRepo.GetCurrentBalance(student.StudentId, student.AcademicYearId);
                }
            }

            return View(model);
        }
    }
}
