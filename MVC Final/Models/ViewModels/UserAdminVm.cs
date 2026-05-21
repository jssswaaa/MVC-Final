using System.ComponentModel.DataAnnotations;

namespace MVC_Final.Models.ViewModels
{
    public class UserAdminVm
    {
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [StringLength(120)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required, StringLength(120)]
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Role")]
        public string RoleName { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
