namespace Day12_2
{
    internal class EVExtendedWarranty : Warranty
    {
        protected decimal percent = 0.05m;
        protected int Months = 36;

        public override int GetWarrantyPeriod(Vechicle v)
        {
            if (v == null)
            {
                throw new ArgumentNullException(nameof(v));
            }

            if (!(v is ElectricCar))
            {
                throw new ArgumentNullException(nameof(v));
            }

            return Months;
        }

        public override decimal CalculateWarrantyCost(Vechicle v)
        {
            if (v == null)
            {
                throw new ArgumentNullException(nameof(v));
            }

            if(!(v is ElectricCar))
            {
                throw new ArgumentNullException(nameof(v));
            }

            return v.GetPrice() * percent;
        }
    }
}
