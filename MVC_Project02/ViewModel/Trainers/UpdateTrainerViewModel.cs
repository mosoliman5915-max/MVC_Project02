using MVC_Project02.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project02.ViewModel.Trainers
{
    public class UpdateTrainerViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        public string Phone { get; set; } = null!;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public Specialities Specialities { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        // Address Properties
        [Required]
        [Range(1, 99999)]
        public int BuildingNumber { get; set; }

        [Required]
        public string Street { get; set; } = null!;

        [Required]
        public string City { get; set; } = null!;
    }
}