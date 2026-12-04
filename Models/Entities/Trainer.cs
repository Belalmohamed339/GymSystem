namespace GymSystem.Models.Entities
{
    public class Trainer : Gymuser
    {
        public DateTime HireDate { get; set; }

        #region Relationships
        public ICollection<Session> Sessions { get; set; }=new HashSet<Session>();
        #endregion
    }
}
