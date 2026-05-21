using System.ComponentModel.DataAnnotations;

namespace MVC_Final.Models.ViewModels
{
    public class CourseEditVm
    {
        public int CourseId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
