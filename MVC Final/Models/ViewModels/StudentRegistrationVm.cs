using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace MVC_Final.Models.ViewModels
{
    public class StudentRegistrationVm
    {
        [StringLength(30)]
        [Display(Name = "Student Number")]
        public string StudentNumber { get; set; }

        public int StudentId { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [Range(1, 6)]
        [Display(Name = "Year Level")]
        public byte YearLevel { get; set; }

        [Range(0, 999)]
        [Display(Name = "Units Enrolled")]
        public decimal UnitsEnrolled { get; set; }

        [Required]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Academic Year")]
        public int AcademicYearId { get; set; }

        public IEnumerable<SelectListItem> CourseOptions { get; set; }
        public IEnumerable<SelectListItem> AcademicYearOptions { get; set; }
    }
}
