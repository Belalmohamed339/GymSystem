using System.ComponentModel.DataAnnotations;

namespace GymSystem.Models.Entities
{
    public class Plan :BaseEntity
    {

        public string  Name { get; set; }

        public string Description { get; set; }
       
        public int DurationDays { get; set; }

        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        #region Relationships
        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
