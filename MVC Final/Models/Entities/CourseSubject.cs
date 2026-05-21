namespace MVC_Final.Models.Entities
{
    public class CourseSubject
    {
        public int CourseSubjectId { get; set; }
        public int CourseId { get; set; }
        public int SubjectId { get; set; }
        public byte YearLevel { get; set; }
        public string Semester { get; set; }
        
        public virtual Subject Subject { get; set; }
    }
}
