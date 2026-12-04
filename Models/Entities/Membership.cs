namespace GymSystem.Models.Entities
{
    public class Membership:BaseEntity
    {
        public Plan plan { get; set; }
        public int planId { get; set; }

        public Member member { get; set; }
        public int memberId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
