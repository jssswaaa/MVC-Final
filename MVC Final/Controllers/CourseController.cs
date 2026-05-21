using System;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class CourseController : Controller
    {
        private readonly CourseRepository _repository = new CourseRepository();

        public ActionResult Index()
        {
            return View(_repository.GetAllForManagement());
        }

        public ActionResult Create()
        {
            return View(new CourseEditVm { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CourseEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Create(vm);
                TempData["Success"] = "Course created.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to save: " + ex.Message);
                return View(vm);
            }
        }

        public ActionResult Edit(int id)
        {
            var c = _repository.GetById(id);
            if (c == null) return HttpNotFound();
            var vm = new CourseEditVm
            {
                CourseId = c.CourseId,
                CourseCode = c.CourseCode,
                CourseName = c.CourseName,
                IsActive = c.IsActive
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CourseEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Update(vm);
                TempData["Success"] = "Course updated.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to save: " + ex.Message);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id)
        {
            var c = _repository.GetById(id);
            if (c == null) return HttpNotFound();
            _repository.SetActive(id, !c.IsActive);
            TempData["Success"] = c.IsActive ? "Course deactivated." : "Course activated.";
            return RedirectToAction("Index");
        }
    }
}
