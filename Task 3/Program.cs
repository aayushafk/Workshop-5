using System;

class Program
{
    static void Main(string[] args)
    {
       
        NepaliTeacher nepTeacher = new NepaliTeacher();
        nepTeacher.Name = "Mr. Sharma";
        Console.WriteLine("Nepali Teacher: " + nepTeacher.Name);
        nepTeacher.Teaching();       
        nepTeacher.SalaryInfo();     

        Console.WriteLine();

        
        EnglishTeacher engTeacher = new EnglishTeacher();
        engTeacher.Name = "Ms. Smith";
        Console.WriteLine("English Teacher: " + engTeacher.Name);
        engTeacher.Teaching();       
        engTeacher.SalaryInfo();     

        Console.ReadLine();
    }
}
