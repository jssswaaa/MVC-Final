namespace MVC_Final.Models.ViewModels
{
    public class ScholarshipListVm
    {
        public int ScholarshipId { get; set; }
        public string ScholarshipName { get; set; }
        public string DeductionType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
    }
}
