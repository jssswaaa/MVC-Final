using System;
using System.Web.Mvc;
using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Controllers
{
    public class TransactionController : Controller
    {
        private readonly TransactionRepository _repository = new TransactionRepository();
        private readonly StudentRepository _studentRepository = new StudentRepository();

        private static System.Web.Mvc.SelectListItem[] PaymentMethodList()
        {
            return new[]
            {
                new System.Web.Mvc.SelectListItem { Value = "Cash",   Text = "Cash"   },
                new System.Web.Mvc.SelectListItem { Value = "Check",  Text = "Check"  },
                new System.Web.Mvc.SelectListItem { Value = "Online", Text = "Online" }
            };
        }

        // GET: Transaction/Index - list of students to pay
        public ActionResult Index()
        {
            var students = _studentRepository.GetAllStudents();
            return View(students);
        }

        // GET: Transaction/MakePayment/5
        public ActionResult MakePayment(int id)
        {
            var student = _studentRepository.GetStudentById(id);
            if (student == null) return HttpNotFound();

            var vm = new PaymentVm
            {
                StudentId           = student.StudentId,
                StudentName         = student.FirstName + " " + student.LastName,
                StudentNumber       = student.StudentNumber,
                PaymentMethodOptions = PaymentMethodList()
            };

            return View(vm);
        }

        // POST: Transaction/MakePayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MakePayment(PaymentVm vm)
        {
            // Always re-populate options
            vm.PaymentMethodOptions = PaymentMethodList();

            // Manual validation based on payment method
            if (string.IsNullOrWhiteSpace(vm.PaymentMethod))
            {
                ModelState.AddModelError("PaymentMethod", "Please select a payment method.");
                return View(vm);
            }

            if (vm.Amount <= 0)
            {
                ModelState.AddModelError("Amount", "Amount must be greater than zero.");
                return View(vm);
            }

            switch (vm.PaymentMethod)
            {
                case "Cash":
                    // Cash only needs Amount + Date
                    if (vm.PaymentDate == null)
                    {
                        ModelState.AddModelError("PaymentDate", "Please enter the date of payment.");
                        return View(vm);
                    }
                    // Clear reference fields - not needed for cash
                    vm.ReferenceNumber = null;
                    vm.PayerName = null;
                    // Auto-generate OR number for cash
                    if (string.IsNullOrWhiteSpace(vm.ORNumber))
                        vm.ORNumber = "CASH-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    break;

                case "Check":
                    if (string.IsNullOrWhiteSpace(vm.ReferenceNumber))
                    {
                        ModelState.AddModelError("ReferenceNumber", "Please enter the check reference number.");
                        return View(vm);
                    }
                    if (string.IsNullOrWhiteSpace(vm.PayerName))
                    {
                        ModelState.AddModelError("PayerName", "Please enter the name on the check.");
                        return View(vm);
                    }
                    if (string.IsNullOrWhiteSpace(vm.ORNumber))
                        vm.ORNumber = vm.ReferenceNumber;
                    break;

                case "Online":
                    if (string.IsNullOrWhiteSpace(vm.ReferenceNumber))
                    {
                        ModelState.AddModelError("ReferenceNumber", "Please enter the online transaction reference number.");
                        return View(vm);
                    }
                    if (string.IsNullOrWhiteSpace(vm.PayerName))
                    {
                        ModelState.AddModelError("PayerName", "Please enter the sender's name.");
                        return View(vm);
                    }
                    if (string.IsNullOrWhiteSpace(vm.ORNumber))
                        vm.ORNumber = vm.ReferenceNumber;
                    break;

                default:
                    ModelState.AddModelError("PaymentMethod", "Invalid payment method selected.");
                    return View(vm);
            }

            try
            {
                _repository.CreatePayment(vm);
                TempData["Success"] = string.Format(
                    "Payment of {0:N2} via {1} recorded successfully!",
                    vm.Amount,
                    vm.PaymentMethod);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to record payment: " + ex.Message);
                return View(vm);
            }
        }
    }
}
