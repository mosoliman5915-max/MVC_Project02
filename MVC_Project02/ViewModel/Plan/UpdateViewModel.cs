using System.ComponentModel.DataAnnotations;

namespace MVC_Project02.ViewModel.Plan
{
    public class UpdateViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Plan name")]
        public string PlanName { get; set; } = "";

        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }
    }
}
