using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Day12_2
{
    internal class ElectricCar : Vechicle
    {

        protected decimal basePrice;
        protected decimal ecoDiscount;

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

        public decimal EcoDiscount
        {
            get => ecoDiscount;
            set
            {
                if (value >= 0)
                {
                    ecoDiscount = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public ElectricCar(string m, string mod, int y, int mil, decimal bases, decimal eco) : base(m, mod, y, mil)
        {
            BasePrice = bases;
            EcoDiscount = eco;
        }

        public override decimal GetPrice()
        {
            return Math.Max(BasePrice - EcoDiscount, 5000m);
        }

    }
}
