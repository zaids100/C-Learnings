class Student
{
    public string Name;
    public int Age;
    public string Grade;

    public Student(string name, int age, string grade)
    {
        Name = name;
        Age = age;
        Grade = grade;
    }

    public void PrintStudentInfo()
    {
        Console.WriteLine("\n----- Student Information -----");
        Console.WriteLine($"Name  : {Name}");
        Console.WriteLine($"Age   : {Age}");
        Console.WriteLine($"Grade : {Grade}");
    }
}