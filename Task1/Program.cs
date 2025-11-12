using System;

namespace PracticeWork6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Journalists team = new Journalists(5);
            team.Add(new Journalist("Іваненко", 45, 12000));
            team.Add(new Journalist("Петренко", 32, 18000));
            team.Add(new Journalist("Коваль", 27, 9500));
            team.Add(new Journalist("Шевченко", 40, 15000));
            team.Add(new Journalist("Гнатюк", 30, 11000));

            Console.WriteLine("Список журналістів (початковий):");
            foreach (var j in team) j.ShowInfo();

            team.SortBySalary();
            Console.WriteLine("\nСписок журналістів (відсортований за зарплатою):");
            foreach (var j in team) j.ShowInfo();

            Console.ReadKey();
        }
    }
}
