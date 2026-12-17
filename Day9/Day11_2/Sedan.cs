using System;
using System.Collections.Generic;
using System.Text;

namespace Day12_2
{
    internal class Sedan : Vechicle
    {

        protected decimal basePrice;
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

        public Sedan(string m, string mod, int y, int mil, decimal bases) : base(m, mod, y, mil)
        {
            BasePrice = bases;
        }

        public override decimal GetPrice()
        {
            return BasePrice;
        }

        public new string GetInfo()
        {
            return $"{Year} {Make} {Model} (Sedan) | Comfort pack | mileage: {Mileage}";
        }
    }
}
