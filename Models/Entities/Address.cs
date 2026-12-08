namespace GymSystem.Models.Entities
{
    public class Address
    {
        public string City { get; set; }
        public int BuildingNo { get; set; }
        public string Street { get; set; }
        override public string ToString()
        {
            return $"{BuildingNo} {Street}, {City}";
        }

    }
}
