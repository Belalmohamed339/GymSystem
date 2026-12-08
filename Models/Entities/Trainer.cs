using GymSystem.Models.Entities.Enums;

namespace GymSystem.Models.Entities
{
    public class Trainer : Gymuser
    {
        public DateTime HireDate { get; set; }
        public Specialties specialties { get; set; }

        #region Relationships
        public ICollection<Session> Sessions { get; set; }=new HashSet<Session>();
        #endregion
    }
}
