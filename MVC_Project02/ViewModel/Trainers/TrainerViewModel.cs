using MVC_Project02.Entities.Enums;

namespace MVC_Project02.ViewModel.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Specialities Specialities { get; set; }
        public DateTime HireDate { get; set; }
        public string Address { get; set; } = null!;
    }
}