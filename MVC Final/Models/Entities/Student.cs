using System;
using System.ComponentModel.DataAnnotations;

namespace MVC_Final.Models.Entities
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required, StringLength(30)]
        public string StudentNumber { get; set; }

        [Required, StringLength(80)]
        public string FirstName { get; set; }

        [Required, StringLength(80)]
        public string MiddleName { get; set; }

        [Required, StringLength(80)]
        public string LastName { get; set; }

        [Range(1, 6)]
        public byte YearLevel { get; set; }

        [Range(0, 999)]
        public decimal UnitsEnrolled { get; set; }

        public int CourseId { get; set; }
        public int AcademicYearId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
