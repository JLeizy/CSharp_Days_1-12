namespace Day12_1
{

    internal class Program
    {
        static void Main(string[] args)
        {

            Abstract_Student[] mass = new Abstract_Student[10];
            mass[0] = new DefaultStudent("Иванов И.И.", 20, "Обычный");
            mass[1] = new DefaultStudent("Петров П.П.", 15, "Обычный");
            mass[2] = new DefaultStudent("Сидоров С.С.", 10, "Обычный");
            mass[3] = new DefaultStudent("Кузнецов К.К.", 5, "Обычный");
            mass[4] = new DefaultStudent("Смирнов С.С.", 18, "Обычный");

            mass[5] = new SmartStudent("Васильев В.В.", 20, "Сообразительный");
            mass[6] = new SmartStudent("Николаев Н.Н.", 12, "Сообразительный");
            mass[7] = new SmartStudent("Фёдоров Ф.Ф.", 11, "Сообразительный");
            mass[8] = new SmartStudent("Михайлов М.М.", 3, "Сообразительный");

            mass[9] = new GeniusStudent("Александров А.А.", 1, "Гений");

            Console.WriteLine("Сдача зачета");
            foreach (Abstract_Student x in mass)
            {
                Console.WriteLine($"Студент: {x}\nСдал ли зачет: {x.PassExam()}\nТип студента: {x.GetStudentType()}");
                Console.WriteLine();
            }
        }
    }
}