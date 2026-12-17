namespace Day12_2
{
    internal class SUV : Vechicle
    {

        protected decimal basePrice;
        protected decimal awdMarkUp;

        public decimal BasePrice
        {
            get => basePrice;
            set
            {
                if (value > 0)
                {
                    basePrice = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public decimal AWDMarkUp
        {
            get => awdMarkUp;
            set
            {
                if (value >= 0)
                {
                    awdMarkUp = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public SUV(string m, string mod, int y, int mil, decimal bases, decimal awd) : base(m, mod, y, mil)
        {
            BasePrice = bases;
            AWDMarkUp = awd;
        }

        public override decimal GetPrice()
        {
            return BasePrice + AWDMarkUp;
        }

    }
}
