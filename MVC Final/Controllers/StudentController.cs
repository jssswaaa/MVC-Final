using System;
using System.Linq;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentRepository _repository = new StudentRepository();

        public ActionResult Index()
        {
            var students = _repository.GetAllStudents();
            return View(students);
        }


        public ActionResult Create()
        {
            var vm = new StudentRegistrationVm
            {
                StudentNumber = _repository.GetNextStudentNumber(),
                CourseOptions = _repository.GetCourses().Select(c => new SelectListItem { Value = c.CourseId.ToString(), Text = c.CourseName }),
                AcademicYearOptions = _repository.GetAcademicYears().Select(y => new SelectListItem { Value = y.AcademicYearId.ToString(), Text = y.YearLabel })
            };
            return View("~/Views/Student/Create.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StudentRegistrationVm vm)
        {
            vm.CourseOptions = _repository.GetCourses().Select(c => new SelectListItem { Value = c.CourseId.ToString(), Text = c.CourseName });
            vm.AcademicYearOptions = _repository.GetAcademicYears().Select(y => new SelectListItem { Value = y.AcademicYearId.ToString(), Text = y.YearLabel });

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                var studentNumber = _repository.CreateStudent(vm);
                TempData["Success"] = "Student account created. Assigned Student Number: " + studentNumber;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to create student: " + ex.Message);
                return View(vm);
            }
        }

        public ActionResult Edit(int id)
        {
            var student = _repository.GetStudentById(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            var vm = new StudentRegistrationVm
            {
                StudentId = student.StudentId,
                StudentNumber = student.StudentNumber,
                FirstName = student.FirstName,
                MiddleName = student.MiddleName,
                LastName = student.LastName,
                YearLevel = student.YearLevel,
                UnitsEnrolled = student.UnitsEnrolled,
                CourseId = student.CourseId,
                AcademicYearId = student.AcademicYearId,
                CourseOptions = _repository.GetCourses().Select(c => new SelectListItem { Value = c.CourseId.ToString(), Text = c.CourseName }),
                AcademicYearOptions = _repository.GetAcademicYears().Select(y => new SelectListItem { Value = y.AcademicYearId.ToString(), Text = y.YearLabel })
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StudentRegistrationVm vm)
        {
            vm.CourseOptions = _repository.GetCourses().Select(c => new SelectListItem { Value = c.CourseId.ToString(), Text = c.CourseName });
            vm.AcademicYearOptions = _repository.GetAcademicYears().Select(y => new SelectListItem { Value = y.AcademicYearId.ToString(), Text = y.YearLabel });

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.UpdateStudent(vm);
                TempData["Success"] = "Student account updated.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to update student: " + ex.Message);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                _repository.DeleteStudent(id);
                TempData["Success"] = "Student account deleted.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Unable to delete student: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public JsonResult GetCourseSubjects(int courseId, int yearLevel)
        {
            var subjects = _repository.GetCourseSubjects(courseId, yearLevel);
            var result = subjects.Select(s => new {
                s.SubjectCode,
                s.Description,
                s.Units
            });
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
