namespace GymSystem.Models.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        #region Relationships
        public Trainer Trainer { get; set; }
        public int TrainerID { get; set; }

        #endregion
    }
}
