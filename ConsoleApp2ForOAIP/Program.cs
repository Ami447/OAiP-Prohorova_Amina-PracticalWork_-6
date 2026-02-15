using System;

namespace DanceStudio
{
    public class Dancer
    {
        public string Name { get; set; }
        public string Style { get; set; }
        public int ExperienceYears { get; set; }
        public string Level { get; set; }

        public Dancer(string name, string style, int expYears, string level) =>
            (Name, Style, ExperienceYears, Level) = (name, style, expYears, level);

        public void WarmUp() => Console.WriteLine($"{Name} делает разминку");
        public void Introduce() => Console.WriteLine($"Я {Name}, танцую {Style}. Уровень: {Level}");

        public virtual void Dance() => Console.WriteLine($"{Name} танцует {Style}");
        public virtual string GetRank() => ExperienceYears < 2 ? "Начинающий" : ExperienceYears < 5 ? "Опытный" : "Мастер";

        public void Rest() => Console.WriteLine($"{Name} отдыхает");
        public void ChangeStyle(string newStyle) =>
            Console.WriteLine($"{Name} меняет стиль {Style} на {newStyle}");
    }

    public class Instructor : Dancer
    {
        public int GroupCount { get; set; }
        public decimal SalaryPerHour { get; set; }

        public Instructor(string name, string style, int expYears, string level,
                          int groupCount, decimal ratePerHour)
            : base(name, style, expYears, level) =>
            (GroupCount, SalaryPerHour) = (groupCount, ratePerHour);

        public override void Dance()
        {
            base.Dance();
            Console.WriteLine($"{Name} показывает технику ученикам");
        }

        public override string GetRank() =>
            $"Преподаватель{(ExperienceYears > 10 ? "-про" : "")} ({base.GetRank()})";

        public new void Rest() =>
            Console.WriteLine($"{Name} (преподаватель) отдыхает");

        public new void ChangeStyle(string newStyle)
        {
            Console.WriteLine($"{Name} меняет стиль преподавания на {newStyle}, группы перешли на новый стиль");
            Style = newStyle;
        }
        public void ConductLesson() =>
            Console.WriteLine($"{Name} ведет {GroupCount} групп");

        public decimal CalculateSalary(int hours) => hours * SalaryPerHour;
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Тема: Танцевальная студия\n");

            var instructor = new Instructor("Настя", "Народные танцы", 8, "Pro", 3, 1500);

            Console.WriteLine($"{instructor.Name}, {instructor.Style}, " +
                             $"{instructor.ExperienceYears} лет, {instructor.Level}\n" +
                             $"Групп: {instructor.GroupCount}, " +
                             $"Зарплата: {instructor.SalaryPerHour} руб/час\n");

            instructor.WarmUp();
            instructor.Introduce();
            Console.WriteLine();

            instructor.Dance();
            Console.WriteLine($"Ранг: {instructor.GetRank()}");
            Console.WriteLine();

            instructor.Rest();
            instructor.ChangeStyle("Hip-Hop");
            Console.WriteLine();

            instructor.ConductLesson();
            Console.WriteLine($"Зарплата: {instructor.CalculateSalary(10)} руб.");
            Console.WriteLine();

            Dancer dancerRef = instructor;
            dancerRef.Rest();
            dancerRef.ChangeStyle("Ballet");
            dancerRef.Dance();
        }
    }
}