using System;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class DiscountController : Controller
    {
        private readonly DiscountRepository _repository = new DiscountRepository();

        public ActionResult Index()
        {
            return View(_repository.GetAll());
        }

        public ActionResult Create()
        {
            return View(new DiscountEditVm { DeductionType = "PERCENT", IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DiscountEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Create(vm);
                TempData["Success"] = "Discount created.";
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
        public ActionResult Edit(DiscountEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _repository.Update(vm);
                TempData["Success"] = "Discount updated.";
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
            TempData["Success"] = vm.IsActive ? "Discount deactivated." : "Discount activated.";
            return RedirectToAction("Index");
        }
    }
}
