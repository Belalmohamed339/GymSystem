namespace GymSystem.Models.ViewModels.SessionViewModel
{
    public class SessionDeleteViewModel
    {
        public int ID { get; set; }
        public string Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Trainername { get; set; }
        public string status { get; set; }
    }
}
