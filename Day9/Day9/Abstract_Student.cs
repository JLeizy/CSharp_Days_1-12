namespace Day12_1
{
    abstract class Abstract_Student
    {
        protected string fio;
        protected int count_zanyatiy;
        protected const int count_all  = 20;

        public string Fio
        {
            get => fio;
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    fio = value;
                }
                else
                {
                    throw new InvalidOperationException("No");
                }
            }
        }

        public int Count_Zanyatiy
        {
            get => count_zanyatiy;
            set
            {
                if(value >= 0 && value <= 20)
                {
                    count_zanyatiy = value;
                }
                else
                {
                    throw new InvalidOperationException("No");
                }
            }
        }

        public int All_Count
        {
            get => count_all;
        }

        public Abstract_Student()
        {
            Fio = "fio";
            Count_Zanyatiy = 1;
        }

        public Abstract_Student(string f, int c)
        {
            Fio = f;
            Count_Zanyatiy = c;
        }

        public override string ToString()
        {
            return $"ФИО: {Fio}, Количество посещенных занятий: {Count_Zanyatiy}, Всего занятий: {All_Count}";
        }

        public abstract bool PassExam();

        public abstract string GetStudentType();

        public bool Chance(double p)
        {
            return Random.Shared.NextDouble() < p;
        }
    }
}
