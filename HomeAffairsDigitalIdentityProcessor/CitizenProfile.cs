using System;

namespace HomeAffairsDigitalIdentityProcessor
{
    public class CitizenProfile
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }

        public CitizenProfile(string fullName, string idNumber, string citizenshipStatus)
        {
            FullName = fullName;
            IDNumber = idNumber;
            CitizenshipStatus = citizenshipStatus;
            Age = CalculateAge(idNumber);
        }

        private int CalculateAge(string idNumber)
        {
            try
            {
                int year = int.Parse(idNumber.Substring(0, 2));
                int month = int.Parse(idNumber.Substring(2, 2));
                int day = int.Parse(idNumber.Substring(4, 2));

                int currentYear = DateTime.Now.Year;
                int century = (year <= currentYear % 100) ? 2000 : 1900;
                int fullYear = century + year;

                DateTime birthDate = new DateTime(fullYear, month, day);
                int age = currentYear - fullYear;

                if (DateTime.Now < birthDate.AddYears(age))
                    age--;

                return age;
            }
            catch
            {
                return -1;
            }
        }

        public string ValidateID()
        {
            if (IDNumber.Length != 13)
                return "Invalid ID: Must contain exactly 13 digits.";

            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                    return "Invalid ID: ID number must be fully numeric.";
            }

            if (Age < 0)
                return "Invalid ID: Could not calculate a valid age.";

            return "Valid ID. Citizen is " + Age + " years old.";
        }
    }
}