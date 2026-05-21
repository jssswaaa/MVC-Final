namespace MVC_Final.Models.ViewModels
{
    public class DiscountListVm
    {
        public int DiscountId { get; set; }
        public string DiscountName { get; set; }
        public string DeductionType { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
    }
}
