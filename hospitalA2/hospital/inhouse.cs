
using System;

namespace hospital
{
    public class inHouse : Patient
    {
        private int discount;

        public inHouse(int patientId, int days, int bedType, int discount)
            : base(patientId, bedType, days)
        {
            this.discount = discount;
        }

        public int Discount
        {
            get { return discount; }
            set { discount = value; }
        }

        public int getBill()
        {
            int totalBill = base.getBill();
            return totalBill * (100 - discount) / 100;
        }
    }
}
