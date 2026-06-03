using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Ticket_8.Models.Base;

namespace Ticket_8.Models
{
    public class Member : BaseEntity
    {
        [Required(ErrorMessage = "Name daxil edilmelidi!")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Ad 5-50 simvol araliginda olmalidir!")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Description daxil edilmelidi!")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Description 5-50 simvol araliginda olmalidir!")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }
}
