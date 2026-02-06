using System;
using System.Collections.Generic;

namespace SchoolApp
{
    class Subject
    {
        public string Name { get; set; }
        public string Teacher { get; set; }
        public int Hours { get; set; }

        public Subject(string name, string teacher, int hours)
        {
            Name = name;
            Teacher = teacher;
            Hours = hours;
        }

        public void CheckNameLength()
        {
            if (Name.Length > 20)
            {
                Console.WriteLine("Название предмета '" + Name + "' слишком длинное.");
            }
            else
            {
                Console.WriteLine("Длина названия '" + Name + "' в норме: " + Name.Length);
            }
        }

        public string GetShortPreview()
        {
            if (Name.Length > 5)
            {
                return Name.Substring(0, 5) + "...";
            }
            return Name;
        }
    }

    class Program
    {
        static void Main()
        {
            List<Subject> subjects = new List<Subject>();

            subjects.Add(new Subject("Математический анализ", "Иванов Иван Иванович", 120));
            subjects.Add(new Subject("История", "Петров Петр Петрович", 50));
            subjects.Add(new Subject("Программирование на C#", "Иванов Иван Иванович", 150));
            subjects.Add(new Subject("Физика", "Сидоров Алексей Сергеевич", 80));

            Console.WriteLine("Список всех предметов (превью):");
            foreach (Subject s in subjects)
            {
                Console.WriteLine("- " + s.GetShortPreview());
            }

            Console.WriteLine("\n--- Работа со строками ---");
            string rawSearch = "иванов";
            string searchName = rawSearch.ToUpper();
            
            Console.WriteLine("Поиск преподавателя: " + searchName);
            
            foreach (Subject s in subjects)
            {
                if (s.Teacher.ToUpper().Contains(searchName))
                {
                    string teacherInfo = s.Teacher.Replace(" ", "_");
                    string[] nameParts = s.Teacher.Split(' ');
                    string lastName = nameParts[0];

                    Console.WriteLine("Найден предмет: " + s.Name.ToLower());
                    Console.WriteLine("Фамилия преподавателя: " + lastName);
                    Console.WriteLine("Формат для системы: " + teacherInfo);
                    s.CheckNameLength();
                }
            }

            int totalHours = 0;
            foreach (Subject s in subjects)
            {
                totalHours += s.Hours;
            }

            Console.WriteLine("\nОбщее количество часов по всем предметам: " + totalHours);
            
            Console.ReadLine();
        }
    }
}