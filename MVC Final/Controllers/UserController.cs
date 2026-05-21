using System;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public ActionResult Index()
        {
            var users = _userRepository.GetUsers();
            return View(users);
        }

        public ActionResult Create()
        {
            return View(new UserAdminVm { IsActive = true, RoleName = "Staff" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserAdminVm vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Password))
            {
                ModelState.AddModelError(nameof(vm.Password), "Password is required for new users.");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                _userRepository.CreateUser(vm);
                TempData["Success"] = "User created.";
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
            var vm = _userRepository.GetUserForEdit(id);
            if (vm == null) return HttpNotFound();
            vm.Password = null;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserAdminVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
                var existing = _userRepository.GetUserForEdit(vm.UserId);
                if (existing == null) return HttpNotFound();

                if (string.Equals(existing.RoleName, "Admin", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(vm.RoleName, "Admin", StringComparison.OrdinalIgnoreCase)
                    && _userRepository.CountActiveAdmins() <= 1
                    && existing.IsActive)
                {
                    ModelState.AddModelError(nameof(vm.RoleName), "Cannot remove the last active administrator.");
                    return View(vm);
                }

                _userRepository.UpdateUser(vm);
                TempData["Success"] = "User updated.";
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
            var u = _userRepository.GetUserForEdit(id);
            if (u == null) return HttpNotFound();

            if (u.IsActive && string.Equals(u.RoleName, "Admin", StringComparison.OrdinalIgnoreCase)
                && _userRepository.CountActiveAdmins() <= 1)
            {
                TempData["Error"] = "Cannot deactivate the last active administrator.";
                return RedirectToAction("Index");
            }

            _userRepository.SetUserActive(id, !u.IsActive);
            TempData["Success"] = u.IsActive ? "User deactivated." : "User activated.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View(new LoginVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (_userRepository.IsValidLogin(vm.Username, vm.Password))
            {
                Session["CurrentUser"] = vm.Username;
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Invalid username or password.");
            return View(vm);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
