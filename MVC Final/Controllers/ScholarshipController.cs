using System;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class ScholarshipController : Controller
    {
        private readonly ScholarshipRepository _repository = new ScholarshipRepository();

        public ActionResult Index()
        {
            return View(_repository.GetAll());
        }

        public ActionResult Create()
        {
            return View(new ScholarshipEditVm { DeductionType = "PERCENT", IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ScholarshipEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Create(vm);
                TempData["Success"] = "Scholarship created.";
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
            var vm = _repository.GetEditVm(id);
            if (vm == null) return HttpNotFound();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ScholarshipEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Update(vm);
                TempData["Success"] = "Scholarship updated.";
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
            var vm = _repository.GetEditVm(id);
            if (vm == null) return HttpNotFound();
            _repository.SetActive(id, !vm.IsActive);
            TempData["Success"] = vm.IsActive ? "Scholarship deactivated." : "Scholarship activated.";
            return RedirectToAction("Index");
        }
    }
}
