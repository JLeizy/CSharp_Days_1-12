using Microsoft.VisualBasic.FileIO;

namespace Day12_2
{
    abstract class Vechicle
    {
        protected string make;
        protected string model;
        protected int year;
        protected int mileage;

        public string Make
        {
            get => make;
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    make = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public string Model
        {
            get => model;
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    model = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if(value >= 1980 && value <= 2026)
                {
                    year = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public virtual int Mileage
        {
            get => mileage;
            set
            {
                if(value >= 0)
                {
                    mileage = value;
                }
                else
                {
                    throw new InvalidOperationException("Некорректность");
                }
            }
        }

        public Vechicle(string m, string mod, int y, int mil)
        {
            Make = m;
            Model = mod;
            Year = y;
            Mileage = mil;
        }

        public abstract decimal GetPrice();
        public virtual string GetInfo()
        {
            return $"{Year} {Make} {Model} | mileage: {Mileage}";
        }
    }
}
