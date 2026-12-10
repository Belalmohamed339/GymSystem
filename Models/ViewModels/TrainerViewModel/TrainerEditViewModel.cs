using GymSystem.Models.Entities.Enums;

namespace GymSystem.Models.ViewModels.TrainerViewModel
{
    public class TrainerEditViewModel
    {
        public int ID { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string street { get; set; }
        public int BuildingNo { get; set; }
        public string City { get; set; }
        public Specialties specialties { get; set; }
    }
}
