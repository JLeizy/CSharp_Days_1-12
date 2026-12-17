namespace Day12_1
{
    internal class DefaultStudent: Abstract_Student
    {
        protected string studentType;

        public string StudentType
        {
            get => studentType; 
            set
            {
                if(value == "Обычный" ||  value == "обычный")
                {
                    studentType = value;
                }
                else
                {
                    throw new InvalidOperationException("No");
                }
            }
        }

        public DefaultStudent() : base()
        {
            StudentType = "Обычный";
        }

        public DefaultStudent(string f, int c, string type) : base(f, c)
        {
            StudentType = type;
        }

        public override string ToString()
        {
            return base.ToString() + $" Статус: {StudentType}";
        }

        public override bool PassExam()
        {
            if(Count_Zanyatiy == 20)
            {
                return true;
            }
            else if(Count_Zanyatiy > 10)
            {
                return Chance(0.5);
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
