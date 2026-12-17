using System;
using System.Collections.Generic;
using System.Text;

namespace Day12_2
{
    internal class StandardWarranty : Warranty
    {
        public override int GetWarrantyPeriod(Vechicle v)
        {
            if(v == null)
            {
                throw new ArgumentNullException(nameof(v));
            }

            int age = DateTime.Now.Year - v.Year;

            if(age <= 2)
            {
                return 24;
            }
            else
            {
                return 12;
            }
        }

        public override decimal CalculateWarrantyCost(Vechicle v)
        {
            if (v == null)
            {
                throw new ArgumentNullException("Некорректность");
            }

            return v.GetPrice() * 0.03m;

        }
    }
}
