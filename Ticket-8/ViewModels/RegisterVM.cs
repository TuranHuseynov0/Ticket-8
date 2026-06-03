using System.ComponentModel.DataAnnotations;

namespace Ticket_8.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Ad daxil edilməlidir!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 simvol aralığında olmalıdır!")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email daxil edilməlidir!")]
        [EmailAddress(ErrorMessage = "Email formatı düzgün deyil!")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə daxil edilməlidir!")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvol olmalıdır!")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifrə")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrə təkrarı daxil edilməlidir!")]
        [Compare(nameof(Password), ErrorMessage = "Şifrələr uyğun gəlmir!")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifrə təkrarı")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
