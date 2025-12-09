using System;
using System.Collections.Generic;
using SynergyPractice;

namespace SynergyPracticeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Worker> workers = new List<Worker>();

            Console.Write("Введите количество работников: ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nРаботник #{i + 1}");

                Console.Write("Фамилия и инициалы: ");
                string fullName = Console.ReadLine() ?? string.Empty;

                Console.Write("Должность: ");
                string position = Console.ReadLine() ?? string.Empty;

                Console.Write("Зарплата: ");
                decimal salary = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("Год поступления на работу: ");
                int startYear = int.Parse(Console.ReadLine() ?? "0");

                Worker w = new Worker(fullName, position, salary, startYear);
                workers.Add(w);
            }

            Console.Write("\nВведите минимальный стаж (лет): ");
            int minExperience = int.Parse(Console.ReadLine() ?? "0");

            int currentYear = DateTime.Now.Year;
            bool found = false;

            Console.WriteLine("\nРаботники с требуемым стажем:");

            foreach (Worker w in workers)
            {
                int exp = w.GetExperience(currentYear);
                if (exp > minExperience)
                {
                    Console.WriteLine(w.FullName);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Работников с указанным стажем не найдено.");
            }

            Console.WriteLine("\nДля выхода нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
