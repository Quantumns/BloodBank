using System.Collections.Generic;
using System.IO;

namespace BloodBank
{
    using System.Collections.Generic;
    using System.IO;

    public static class DonorHandler
    {
        private static List<Donor> donors = new List<Donor>();

        public static List<Donor> Donors
        {
            get { return donors; }
        }

        public static void SaveDonorsToFile(string filePath)
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            using (StreamWriter writer = new StreamWriter(fileStream))
            {
                foreach (Donor donor in Donors)
                {
                    string line = $"{donor.Name},{donor.Surname},{donor.SocialId},{donor.PhoneNumber},{donor.Email},{donor.BloodType}";
                    writer.WriteLine(line);
                }
            }
        }

        public static void LoadDonorsFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                Donors.Clear();
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
                using (StreamReader reader = new StreamReader(fileStream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 6)
                        {
                            Donors donor = new Donors
                            {
                                Name = parts[0],
                                Surname = parts[1],
                                SocialId = parts[2],
                                PhoneNumber = parts[3],
                                Email = parts[4],
                                BloodType = parts[5]
                            };
                            Donors.Add(donor);
                        }
                    }
                }
            }
        }
    }



}

