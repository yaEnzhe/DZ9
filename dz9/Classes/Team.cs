using dz9.Enums;

namespace dz9.Classes
{
    public class Team
    {
        public Country Country;
        public int MembersCount;
        public int Points;
        public Team(Country country, int points, int membersCount = 15)
        {
            Country = country;
            MembersCount = membersCount;
            Points = points;
        }
    }
}
