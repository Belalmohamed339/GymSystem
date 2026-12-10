using System.ComponentModel.DataAnnotations.Schema;

namespace GymSystem.Models.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string Trainername { get; set; }
        [NotMapped]

        public string status => (DateTime.Now < StartDate) ? "Upcoming" : (DateTime.Now >= StartDate && DateTime.Now <= EndDate) ? "Ongoing" : "Completed";
        #region Relationships
        public Trainer Trainer { get; set; }
        public int TrainerID { get; set; }

        #endregion
    }
}
