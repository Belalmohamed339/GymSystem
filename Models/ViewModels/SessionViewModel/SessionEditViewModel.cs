using GymSystem.Models.ViewModels.TrainerViewModel;

namespace GymSystem.Models.ViewModels.SessionViewModel
{
    public class SessionEditViewModel
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Trainername { get; set; }

      //  public IEnumerable<TrainerNameforSessionViewModel>trainers { get; set; } = new HashSet<TrainerNameforSessionViewModel>();
    }
}
