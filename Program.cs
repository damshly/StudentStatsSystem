using System;

// Main Entry Point for the application
class Program
{
    static void Main(string[] args)
    {
        // Initialize memory with disk data at startup[cite: 1]
        DiskIO.InitializeProject();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Student Management System ===");
            Console.WriteLine("1. Add New Student");
            Console.WriteLine("2. List All Records");
            Console.WriteLine("3. Search by ID");
            Console.WriteLine("4. Edit Records");
            Console.WriteLine("5. Remove Records");
            Console.WriteLine("6. Performance Analysis");
            Console.WriteLine("0. Exit Application");
            Console.Write("Action: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": AddStudentFlow(); break
                case "2": StudentManager.DisplayAll(); break;
                case "3":
                    Console.Write("Enter ID: ");
                    if (int.TryParse(Console.ReadLine(), out int sId))
                        StudentManager.SearchAndShowStudent(sId, false);
                    break;
                case "4": UpdateStudentFlow(); break;
                case "5":
                    Console.Write("Enter ID to Delete: ");
                    if (int.TryParse(Console.ReadLine(), out int dId))
                        StudentManager.DeleteStudent(dId);
                    break;
                case "6": StudentManager.ShowStatistics(); break;
                case "0":
                    running = false;
                    Console.WriteLine("System Halted.");
                    break;
                default:
                    Console.WriteLine("Invalid Selection.");
                    break;
            }
        }
    }

    // Input flow handler for creating new records
    static void AddStudentFlow()
    {
        try 
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine()!);
            Console.Write("Name: ");
            string name = Console.ReadLine()!;
            Console.Write("Sub1 Grade: ");
            double g1 = double.Parse(Console.ReadLine()!);
            Console.Write("Sub2 Grade: ");
            double g2 = double.Parse(Console.ReadLine()!);
            Console.Write("Sub3 Grade: ");
            double g3 = double.Parse(Console.ReadLine()!);

            StudentManager.AddStudent(id, name, g1, g2, g3);
        } 
        catch 
        {
            // Exception handling for invalid data types during input[cite: 1]
            Console.WriteLine("Data Error: Please provide valid numeric inputs.");
        }
    }

    // Input flow handler for modifying existing records
    static void UpdateStudentFlow()
    {
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        int index = StudentManager.SearchAndShowStudent(id, false);
        if (index == -1) return;

        Console.WriteLine("Note: Press Enter without typing to keep current data.");

        Console.Write($"Name [{DiskIO.Names[index]}]: ");
        string name = Console.ReadLine()!;

        Console.Write($"Grade 1 [{DiskIO.Grades[index, 0]}]: ");
        string g1 = Console.ReadLine()!;

        Console.Write($"Grade 2 [{DiskIO.Grades[index, 1]}]: ");
        string g2 = Console.ReadLine()!;

        Console.Write($"Grade 3 [{DiskIO.Grades[index, 2]}]: ");
        string g3 = Console.ReadLine()!;

        StudentManager.UpdateStudent(id, name, g1, g2, g3);
    }
}