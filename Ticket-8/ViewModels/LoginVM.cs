using System.ComponentModel.DataAnnotations;

namespace Ticket_8.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Email daxil edilməlidir!")]
        [EmailAddress(ErrorMessage = "Email formatı düzgün deyil!")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə daxil edilməlidir!")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifrə")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Məni xatırla")]
        public bool RememberMe { get; set; }
    }
}
