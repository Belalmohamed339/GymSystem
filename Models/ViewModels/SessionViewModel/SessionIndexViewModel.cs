namespace GymSystem.Models.ViewModels.SessionViewModel
{
    public class SessionIndexViewModel
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Trainername { get; set; }
        public string status { get; set; }



    }
}
