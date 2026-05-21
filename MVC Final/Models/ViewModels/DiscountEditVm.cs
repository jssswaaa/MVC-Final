using System.ComponentModel.DataAnnotations;

namespace MVC_Final.Models.ViewModels
{
    public class DiscountEditVm
    {
        public int DiscountId { get; set; }

        [Required, StringLength(120)]
        [Display(Name = "Discount Name")]
        public string DiscountName { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Deduction Type")]
        public string DeductionType { get; set; }

        [Required]
        [Display(Name = "Value")]
        public decimal Value { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
