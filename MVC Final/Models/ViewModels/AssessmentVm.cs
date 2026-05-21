using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using MVC_Final.Models.Entities;

namespace MVC_Final.Models.ViewModels
{
    public class AssessmentVm
    {
        [Required]
        public int StudentId { get; set; }

        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public string CourseName { get; set; }

        [Required]
        public int AcademicYearId { get; set; }

        [Required]
        [Display(Name = "Semester")]
        public string Semester { get; set; }

        [Required]
        [Display(Name = "Year Level")]
        public int YearLevel { get; set; }

        [Required]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Assessment Term")]
        public string TermCode { get; set; }

        [Display(Name = "Computed Amount")]
        public decimal ComputedAmount { get; set; }

        [Display(Name = "Scholarship")]
        public int? ScholarshipId { get; set; }

        [Display(Name = "Discount")]
        public int? DiscountId { get; set; }

        public string Notes { get; set; }

        public decimal TuitionPerUnit { get; set; }
        public decimal UnitCount { get; set; }
        public decimal TuitionTotal { get; set; }
        public decimal RegistrationFee { get; set; }
        public decimal MiscFee { get; set; }
        public decimal LabFee { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal ScholarshipDeduction { get; set; }
        public decimal DiscountDeduction { get; set; }
        public decimal AdjustedBase { get; set; }
        public decimal AssessedSoFar { get; set; }
        public decimal TermTargetAmount { get; set; }
        public decimal DueAmount { get; set; }

        public decimal PrelimGross { get; set; }
        public decimal MidtermGross { get; set; }
        public decimal SemiFinalGross { get; set; }
        public decimal FinalGross { get; set; }
        // Final amount for each term (incremental charge)
        public decimal PrelimFinalAmount { get; set; }
        public decimal MidtermFinalAmount { get; set; }
        public decimal SemiFinalFinalAmount { get; set; }
        public decimal FinalFinalAmount { get; set; }

        public IEnumerable<SelectListItem> TermOptions { get; set; }
        public IEnumerable<SelectListItem> StudentOptions { get; set; }
        public IEnumerable<SelectListItem> AcademicYearOptions { get; set; }
        public IEnumerable<SelectListItem> ScholarshipOptions { get; set; }
        public IEnumerable<SelectListItem> DiscountOptions { get; set; }
        public IEnumerable<SelectListItem> CourseOptions { get; set; }
        public IEnumerable<SelectListItem> SemesterOptions { get; set; }
        
        public List<Subject> Subjects { get; set; }
        
        // Form Action flag
        public string ActionType { get; set; }
    }
}
