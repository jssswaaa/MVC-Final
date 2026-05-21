using System;
using System.Linq;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;
using MVC_Final.Services;

namespace MVC_Final.Controllers
{
    public class AssessmentController : Controller
    {
        private readonly AssessmentRepository _repository = new AssessmentRepository();
        private readonly StudentRepository _studentRepository = new StudentRepository();
        private readonly AssessmentService _service = new AssessmentService();

        public ActionResult Index()
        {
            return RedirectToAction("Create");
        }

        public ActionResult Create()
        {
            var vm = BuildVm();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AssessmentVm vm)
        {
            // Always repopulate dropdown options first
            PopulateOptions(vm);

            try
            {
                // --- VIEW TUITION ---
                if (vm.ActionType == "ViewTuition")
                {
                    if (vm.StudentId <= 0 || vm.AcademicYearId <= 0)
                    {
                        ModelState.AddModelError("", "Please select a student and academic year.");
                        return View(vm);
                    }

                    // Clear irrelevant model-state errors so the view renders cleanly
                    ModelState.Clear();

                    FillComputation(vm);
                    return View(vm);
                }

                // --- SAVE ASSESSMENT ---
                if (vm.ActionType == "Save")
                {
                    if (vm.StudentId <= 0 || vm.AcademicYearId <= 0)
                    {
                        ModelState.AddModelError("", "Please select a student and academic year.");
                        FillComputation(vm);
                        return View(vm);
                    }

                    if (string.IsNullOrWhiteSpace(vm.TermCode))
                    {
                        ModelState.AddModelError("", "Please select a term.");
                        FillComputation(vm);
                        return View(vm);
                    }

                    // Re-compute so we have fresh figures
                    FillComputation(vm);

                    if (vm.DueAmount <= 0)
                    {
                        ModelState.AddModelError("", "No amount due for this term. The student may have been fully assessed already.");
                        return View(vm);
                    }

                    _repository.CreateAssessment(vm);

                    TempData["Success"] = string.Format(
                        "Assessment saved! {0} term charged: {1:N2}",
                        vm.TermCode,
                        vm.ComputedAmount);

                    return RedirectToAction("Create");
                }

                // Fallback – just show the blank form
                ModelState.Clear();
                return View(BuildVm());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                FillComputation(vm);
                return View(vm);
            }
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private void FillComputation(AssessmentVm vm)
        {
            if (vm.StudentId <= 0) return;

            var student = _studentRepository.GetStudentById(vm.StudentId);
            if (student == null) return;

            vm.StudentName   = student.FirstName + " " + student.LastName;
            vm.StudentNumber = student.StudentNumber;
            vm.YearLevel     = vm.YearLevel > 0 ? vm.YearLevel : student.YearLevel;
            vm.CourseId      = vm.CourseId > 0 ? vm.CourseId : student.CourseId;

            var course = _studentRepository.GetCourses()
                             .FirstOrDefault(c => c.CourseId == vm.CourseId);
            vm.CourseName = course?.CourseName;

            vm.Subjects = _studentRepository.GetCourseSubjects(vm.CourseId, vm.YearLevel);

            var comp = _service.ComputeAssessment(
                vm.StudentId,
                vm.AcademicYearId,
                vm.TermCode,
                vm.ScholarshipId,
                vm.DiscountId);

            vm.TuitionPerUnit      = comp.TuitionPerUnit;
            vm.UnitCount           = comp.UnitCount;
            vm.TuitionTotal        = comp.TuitionTotal;
            vm.RegistrationFee     = comp.RegistrationFee;
            vm.MiscFee             = comp.MiscFee;
            vm.LabFee              = comp.LabFee;
            vm.BaseAmount          = comp.BaseAmount;
            vm.ScholarshipDeduction = comp.ScholarshipDeduction;
            vm.DiscountDeduction   = comp.DiscountDeduction;
            vm.AdjustedBase        = comp.AdjustedBase;
            vm.AssessedSoFar       = comp.AssessedSoFar;
            vm.TermTargetAmount    = comp.TermTargetAmount;
            vm.DueAmount           = comp.DueAmount;
            vm.PrelimGross         = comp.PrelimGross;
            vm.MidtermGross        = comp.MidtermGross;
            vm.SemiFinalGross      = comp.SemiFinalGross;
            vm.FinalGross          = comp.FinalGross;
            vm.PrelimFinalAmount   = comp.PrelimFinalAmount;
            vm.MidtermFinalAmount  = comp.MidtermFinalAmount;
            vm.SemiFinalFinalAmount = comp.SemiFinalFinalAmount;
            vm.FinalFinalAmount    = comp.FinalFinalAmount;
            vm.ComputedAmount      = comp.DueAmount;
        }

        private void PopulateOptions(AssessmentVm vm)
        {
            vm.TermOptions = TermOptions();

            vm.StudentOptions = _studentRepository.GetAllStudents()
                .Select(s => new SelectListItem
                {
                    Value = s.StudentId.ToString(),
                    Text  = s.StudentNumber + " - " + s.LastName + ", " + s.FirstName
                });

            vm.AcademicYearOptions = _studentRepository.GetAcademicYears()
                .Select(y => new SelectListItem
                {
                    Value = y.AcademicYearId.ToString(),
                    Text  = y.YearLabel
                });

            vm.ScholarshipOptions = _repository.GetScholarships()
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name });

            vm.DiscountOptions = _repository.GetDiscounts()
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name });

            vm.CourseOptions = _studentRepository.GetCourses()
                .Select(c => new SelectListItem { Value = c.CourseId.ToString(), Text = c.CourseName });

            vm.SemesterOptions = new[]
            {
                new SelectListItem { Value = "FirstSemester",  Text = "First Semester" },
                new SelectListItem { Value = "SecondSemester", Text = "Second Semester" }
            };
        }

        private AssessmentVm BuildVm()
        {
            var vm = new AssessmentVm();
            PopulateOptions(vm);
            return vm;
        }

        private static SelectListItem[] TermOptions()
        {
            return new[]
            {
                new SelectListItem { Value = "PRELIM",     Text = "Prelim (53%)"      },
                new SelectListItem { Value = "MIDTERM",    Text = "Midterm (11%)"     },
                new SelectListItem { Value = "SEMI_FINAL", Text = "Semi-Final (11%)"  },
                new SelectListItem { Value = "FINAL",      Text = "Final (25%)"      }
            };
        }
    }
}
