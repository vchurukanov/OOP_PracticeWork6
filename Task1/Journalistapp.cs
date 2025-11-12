using System;
using System.Collections;
using System.Collections.Generic;

namespace PracticeWork6
{
    // Клас Журналіст
    public class Journalist : IComparable
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }

        public Journalist(string name, int age, double salary)
        {
            Name = name;
            Age = age;
            Salary = salary;
        }

        // Реалізація інтерфейсу IComparable – порівняння за віком
        public int CompareTo(object obj)
        {
            Journalist j = obj as Journalist;
            if (j == null)
                throw new ArgumentException("Об'єкт не є журналістом");

            return Age.CompareTo(j.Age);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Ім'я: {Name,-10} | Вік: {Age,3} | Зарплата: {Salary,8} грн");
        }
    }
}
