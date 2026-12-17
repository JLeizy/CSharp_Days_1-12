namespace Day12_2
{
    abstract class Warranty
    {
        public abstract int GetWarrantyPeriod(Vechicle v);
        public abstract decimal CalculateWarrantyCost(Vechicle v);
    }
}
