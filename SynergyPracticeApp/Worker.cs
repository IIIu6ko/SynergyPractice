using System;

namespace SynergyPractice
{
    public class Worker
    {
        public string FullName { get; set; }      // Фамилия и инициалы
        public string Position { get; set; }      // Должность
        public decimal Salary { get; set; }       // Зарплата
        public int StartYear { get; set; }        // Год поступления на работу

        // Конструктор по умолчанию
        public Worker()
        {
            FullName = string.Empty;
            Position = string.Empty;
            Salary = 0m;
            StartYear = DateTime.Now.Year;
        }

        // Конструктор с основными параметрами
        public Worker(string fullName, string position, decimal salary, int startYear)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            StartYear = startYear;
        }

        // Метод изменения полей
        public void Update(string fullName, string position, decimal salary, int startYear)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            StartYear = startYear;
        }

        // Метод отображения полей
        public void Display()
        {
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Должность: {Position}");
            Console.WriteLine($"Зарплата: {Salary}");
            Console.WriteLine($"Год поступления: {StartYear}");
            Console.WriteLine();
        }

        // Метод расчёта стажа
        public int GetExperience(int currentYear)
        {
            return currentYear - StartYear;
        }
    }
}
