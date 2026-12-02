using System;

namespace Lab7_OOP
{
    public abstract class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Id { get; set; }
        public string Email { get; set; }

        protected Person()
        {
            Name = "Неизвестно";
            Age = 0;
            Id = Guid.NewGuid().ToString().Substring(0, 8);
            Email = "нет";
        }

        protected Person(string name, int age, string email) : this()
        {
            Name = name;
            Age = age;
            Email = email;
        }

        public abstract void Work();
        public abstract string GetRole();
        public void DisplayInfo() => Console.WriteLine($"Имя: {Name}, Возраст: {Age}, ID: {Id}, Почта: {Email}");
        public void SendEmail(string message) => Console.WriteLine($"Отправка на {Email}: {message}");
        public void UpdateEmail(string newEmail) { if (newEmail.Contains("@")) Email = newEmail; }
    }

    public class Student : Person
    {
        public string Group { get; set; }
        public double AverageGrade { get; set; }

        public Student() : base()
        {
            Group = "Без группы";
            AverageGrade = 0;
        }

        public Student(string name, int age, string email, string group, double avgGrade) : base(name, age, email)
        {
            Group = group;
            AverageGrade = avgGrade;
        }

        public override void Work() => Console.WriteLine($"{Name} учится.");
        public override string GetRole() => "Студент";
        public void Study() => Console.WriteLine($"{Name} готовится к экзаменам.");
    }

    public class Teacher : Person
    {
        public string Department { get; set; }
        public string Subject { get; set; }

        public Teacher() : base()
        {
            Department = "Общая кафедра";
            Subject = "Не задан";
        }

        public Teacher(string name, int age, string email, string department, string subject) : base(name, age, email)
        {
            Department = department;
            Subject = subject;
        }

        public override void Work() => Console.WriteLine($"{Name} читает лекции по {Subject}.");
        public override string GetRole() => "Преподаватель";
        public void Teach() => Console.WriteLine($"{Name} ведет пару.");
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задача: Реализовать принципы ООП (абстракция, наследование, полиморфизм, инкапсуляция).");
            
            Student student = new Student("Иван", 20, "ivan@mail.ru", "ПИ-21", 4.5);
            Teacher teacher = new Teacher("Петр", 45, "petr@mail.ru", "ИТ", "Программирование");

            Person[] people = { student, teacher };
            foreach (var p in people)
            {
                p.DisplayInfo();
                p.Work();
                p.SendEmail("Привет");
            }

            student.Study();
            teacher.Teach();
            
            Console.WriteLine("Введите новый email для студента:");
            string newEmail = Console.ReadLine();
            student.UpdateEmail(newEmail);
            student.DisplayInfo();
        }
    }
}