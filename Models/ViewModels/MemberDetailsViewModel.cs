namespace GymSystem.Models.ViewModels
{
    public class MemberDetailsViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string DOB { get; set; }
        public string Address { get; set; }

        public string ? PlanName { get; set; }
        public string ? MembershipStartDate { get; set; }
        public string ? MembershipEndDate { get; set; }
        public string MembershipStatues { get; set; }
        public string Gender { get; set; }
    }
}
