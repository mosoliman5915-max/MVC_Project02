namespace MVC_Project02.ViewModel.Members
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PlanName { get; set; } = null!;
        public string? MembershipStatus { get; set; } = null!;

        public string? MemberShipStartDate { get; set; } = null!;
        public string? MemberShipEndDate { get; set; } = null!;

    }
}
