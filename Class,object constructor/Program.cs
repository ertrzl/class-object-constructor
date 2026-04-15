using System.ComponentModel.Design;

namespace Class_object_constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Ertogrul", "Rzali", "PA302", 75);

         student1.GetInfo();
         student1.CheckGraduation();
         student1.GetDiplomDegree();

        }

       class Student
        {
            public string Name;
            public string Surname;
            public string Group;
            public int Point;
            public bool IsGraduated;
            


            public Student(string name, string surname, string group, int point)
            {
                Name = name;
                Surname = surname;
                Group = group;
                Point = point;

                if (point >= 65) 
                    IsGraduated = true;
                else 
                    IsGraduated= false;
            }


            public void GetInfo()
            {
                Console.WriteLine($"Student: {Name} {Surname}, Group: {Group}, Point: {Point}");
            }

            public void CheckGraduation()
            {
                if (IsGraduated)
                    Console.WriteLine("Bu telebe mezun olub");
                else
                    Console.WriteLine("Bu telebe mezun olmayib");
            }

            public void GetDiplomDegree()
            {
                if (Point < 65)
                    Console.WriteLine("Diplom almayib");
                else if (Point >= 65 && Point < 80)
                    Console.WriteLine("Adi Diplom alib");
                else if (Point >= 80 && Point < 90)
                    Console.WriteLine("Seref Diplomu alib");
                else
                    Console.WriteLine("Yuksek Seref diplomu alib");
            }
        }  
    }
}
