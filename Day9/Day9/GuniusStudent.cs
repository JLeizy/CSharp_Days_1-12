namespace Day12_1
{
    internal class GeniusStudent : Abstract_Student
    {

        protected string studentType;

        public string StudentType
        {
            get => studentType;
            set
            {
                if (value == "Гений" || value == "гений")
                {
                    studentType = value;
                }
                else
                {
                    throw new InvalidOperationException("No");
                }
            }
        }

        public GeniusStudent() : base()
        {
            StudentType = "Гений";
        }

        public GeniusStudent(string f, int c, string type) : base(f, c)
        {
            StudentType = type;
        }

        public override string ToString()
        {
            return base.ToString() + $" Статус: {StudentType}";
        }

        public override bool PassExam()
        {
            if (Count_Zanyatiy >= 1)
            {
                return true;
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
