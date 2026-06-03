using System.ComponentModel.DataAnnotations;

namespace Ticket_8.ViewModels
{
    public class EditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name daxil edilmelidi!")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Ad 5-50 simvol aralığında olmalıdır!")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description daxil edilmelidi!")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Description 5-50 simvol aralığında olmalıdır!")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        public string? ExistingImage { get; set; }
        public IFormFile? Image { get; set; }
    }
}
