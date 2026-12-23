namespace LAB_05_SMT
{
    // A class is a blueprint. It keeps data (fields) and work (methods) together.
    internal class Student
    {
        // Private fields: outside code cannot change them directly.
        private string name;
        private string rollNumber;
        private double marks;

        // Constructor: runs automatically when an object is created.
        public Student(string name, string rollNumber, double marks)
        {
            this.name = name;
            this.rollNumber = rollNumber;
            this.marks = marks;
        }

        // Method: shows the stored data of this student.
        public void DisplayInfo()
        {
            Console.WriteLine("Name : " + name);
            Console.WriteLine("Roll : " + rollNumber);
            Console.WriteLine("Marks: " + marks);
            Console.WriteLine("Result: " + (HasPassed() ? "Pass" : "Fail"));
            Console.WriteLine("------------------------------");
        }

        // Method: returns true when marks are 50 or more.
        public bool HasPassed()
        {
            return marks >= 50;
        }
    }
}
