
using System;

namespace hospital
{
    public class Patient
    {
        private int patientId;
        private int bedType;
        private int days;

        public Patient(int patient_id, int bed_type, int day_nos)
        {
            patientId = patient_id;
            bedType = bed_type;
            days = day_nos;
        }

        public int PatientId
        {
            get { return patientId; }
            set { patientId = value; }
        }

        public int BedType
        {
            get { return bedType; }
            set { bedType = value; }
        }

        public int Days
        {
            get { return days; }
            set { days = value; }
        }

        public int getPricePerDay()
        {
            switch (bedType)
            {
                case 1:
                    return 500;
                case 2:
                    return 350;
                case 3:
                    return 200;
                default:
                    return 250;
            }
        }

        public int getBill()
        {
            return days * getPricePerDay();
        }
    }
}
