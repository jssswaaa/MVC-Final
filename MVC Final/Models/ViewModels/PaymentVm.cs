using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace MVC_Final.Models.ViewModels
{
    public class PaymentVm
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public string CourseName { get; set; }
        public decimal CurrentBalance { get; set; }

        public int AcademicYearId { get; set; }

        // OR Number — only required for Check / Online, not Cash
        [Display(Name = "OR Number")]
        [StringLength(50)]
        public string ORNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Payment Date")]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "Reference Number")]
        [StringLength(100)]
        public string ReferenceNumber { get; set; }

        [Display(Name = "Payer / Sender Name")]
        [StringLength(150)]
        public string PayerName { get; set; }

        [Required(ErrorMessage = "Please select a payment method.")]
        [Display(Name = "Payment Method")]
        [StringLength(30)]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Please enter the amount.")]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [StringLength(300)]
        public string Remarks { get; set; }

        public IEnumerable<SelectListItem> PaymentMethodOptions { get; set; }
    }
}
