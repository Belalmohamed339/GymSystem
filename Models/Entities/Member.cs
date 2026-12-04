namespace GymSystem.Models.Entities
{
    public class Member : Gymuser

    {
        public string? Photo { get; set; }

        #region Relationships
        public ICollection<Membership> membersubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
