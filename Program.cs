using LAB_05_SMT;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Student Record");
        Console.WriteLine("------------------------------");

        // Two objects are created from the same Student class.
        Student student1 = new Student("Zahid Bin Naseer", "25-ST-072", 88.5);
        Student student2 = new Student("Bilal Ahmed", "25-ST-091", 45);

        student1.DisplayInfo();
        student2.DisplayInfo();
    }
}
