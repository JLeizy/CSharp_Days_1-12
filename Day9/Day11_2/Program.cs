namespace Day12_2
{  
    internal class Program
    {
        static void Main(string[] args)
        {

            SUV suv = new SUV("Toyota", "RAV4", 2022, 30000, 25000m, 3000m);
            ElectricCar ev = new ElectricCar("Tesla", "Model 3", 2023, 15000, 40000m, 5000m);
            Sedan sedan = new Sedan("Honda", "Civic", 2021, 45000, 18000m);

            Vechicle[] cars = new Vechicle[3];
            cars[0] = suv;
            cars[1] = ev;
            cars[2] = sedan;

            Console.WriteLine("Цены машин:");
            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i].GetPrice());
            }

            Console.WriteLine("Sedan через Sedan:");
            Console.WriteLine(sedan.GetInfo());

            Console.WriteLine("Sedan через Vehicle:");
            Vechicle sedanAsVehicle = sedan;
            Console.WriteLine(sedanAsVehicle.GetInfo());

            Console.WriteLine("SUV через SUV:");
            Console.WriteLine(suv.GetInfo());

            Console.WriteLine("SUV через Vehicle:");
            Vechicle suvAsVehicle = suv;
            Console.WriteLine(suvAsVehicle.GetInfo());

            StandardWarranty standard = new StandardWarranty();
            EVExtendedWarranty evWarranty = new EVExtendedWarranty();

            Console.WriteLine("Обычная гарантия:");
            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine("срок " + standard.GetWarrantyPeriod(cars[i]));
                Console.WriteLine("стоимость " + standard.CalculateWarrantyCost(cars[i]));
            }

            Console.WriteLine("Гарантия для электромобиля:");
            Console.WriteLine("срок " + evWarranty.GetWarrantyPeriod(ev));
            Console.WriteLine("стоимость " + evWarranty.CalculateWarrantyCost(ev));

            Console.WriteLine("Пробуем гарантию для электромобиля на SUV:");
            try
            {
                evWarranty.CalculateWarrantyCost(suv);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Пробуем гарантию для электромобиля на Sedan:");
            try
            {
                evWarranty.CalculateWarrantyCost(sedan);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Проверки на ошибки:");

            try
            {
                new SUV("T", "M", 2020, 0, -1m, 0m);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                new Sedan("T", "M", 2020, 0, 0m);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                new ElectricCar("T", "M", 2020, 0, 1000m, -1m);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                new SUV("T", "M", 1900, 0, 1000m, 0m);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}