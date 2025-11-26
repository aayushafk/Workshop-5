using System;

public class Teacher
{
    
    public string Name { get; set; } = "";

    
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

   
    public void SalaryInfo()
    {
        Console.WriteLine("Salary is 50,000 per month");
    }
}
