namespace Day12_1
{
    internal class SmartStudent : Abstract_Student
    {

        protected string studentType;

        public string StudentType
        {
            get => studentType;
            set
            {
                if (value == "Сообразительный" || value == "сообразительный")
                {
                    studentType = value;
                }
                else
                {
                    throw new InvalidOperationException("No");
                }
            }
        }

        public SmartStudent() : base()
        {
            StudentType = "Сообразительный";
        }

        public SmartStudent(string f, int c, string type) : base(f, c)
        {
            StudentType = type;
        }

        public override string ToString()
        {
            return base.ToString() + $" Статус: {StudentType}";
        }

        public override bool PassExam()
        {
            if (Count_Zanyatiy == 20)
            {
                return true;
            }
            else if (Count_Zanyatiy > 10)
            {
                return Chance(0.7);
            }
            else
            {
                return false;
            }
        }

        public override string GetStudentType()
        {
            return StudentType;
        }
    }
}
