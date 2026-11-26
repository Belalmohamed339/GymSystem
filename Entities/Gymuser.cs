using GymSystem.Entities.Enums;

namespace GymSystem.Entities
{
    public abstract class Gymuser :BaseEntity
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Address address { get; set; }
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }

        


    }
}
