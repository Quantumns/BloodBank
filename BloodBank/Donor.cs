using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodBank
{
    public static class Donor
    {
        public static List<Donors> Donors { get; set; } = new List<Donors>();
    }
    public class Donors  // collection of info for donors
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string SocialId { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string BloodType { get; set; }
    }
}
