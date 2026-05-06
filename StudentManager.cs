using System;

// Logic layer containing the six required system operations[cite: 1]
class StudentManager
{
    // Operation 1: Adding a new record with capacity and duplication checks[cite: 1]
    public static void AddStudent(int id, string name, double g1, double g2, double g3)
    {
        if (DiskIO.CurrentCount >= DiskIO.MaxStudents)
        {
            Console.WriteLine("Storage Limit Reached.");
            return;
        }

        if (SearchAndShowStudent(id, true) != -1)
        {
            Console.WriteLine("Duplicate ID detected.");
            return;
        }

        int index = DiskIO.CurrentCount;
        DiskIO.Ids[index] = id;
        DiskIO.Names[index] = name;
        DiskIO.Grades[index, 0] = g1;
        DiskIO.Grades[index, 1] = g2;
        DiskIO.Grades[index, 2] = g3;
        DiskIO.Averages[index] = (g1 + g2 + g3) / 3.0;

        DiskIO.CurrentCount++;
        DiskIO.SaveToDisk();
        Console.WriteLine("Student record added successfully.");
    }

    // Operation 2: Searching using a linear search algorithm[cite: 1]
    public static int SearchAndShowStudent(int id, bool silentMode)
    {
        for (int i = 0; i < DiskIO.CurrentCount; i++)
        {
            if (DiskIO.Ids[i] == id)
            {
                if (!silentMode)
                {
                    Console.WriteLine($"Result: {DiskIO.Names[i]} | AVG: {DiskIO.Averages[i]:F2}");
                }
                return i;
            }
        }
        return -1;
    }

    // Operation 3: Deleting a record using the Array Shifting method[cite: 1]
    public static void DeleteStudent(int id)
    {
        int index = SearchAndShowStudent(id, true);
        if (index == -1) return;

        // Shift elements to the left to maintain array continuity[cite: 1]
        for (int j = index; j < DiskIO.CurrentCount - 1; j++)
        {
            DiskIO.Ids[j] = DiskIO.Ids[j + 1];
            DiskIO.Names[j] = DiskIO.Names[j + 1];
            DiskIO.Averages[j] = DiskIO.Averages[j + 1];
            DiskIO.Grades[j, 0] = DiskIO.Grades[j + 1, 0];
            DiskIO.Grades[j, 1] = DiskIO.Grades[j + 1, 1];
            DiskIO.Grades[j, 2] = DiskIO.Grades[j + 1, 2];
        }

        DiskIO.CurrentCount--;
        DiskIO.SaveToDisk();
        Console.WriteLine("Record removed from system.");
    }

    // Operation 4: Updating specific fields with input verification[cite: 1]
    public static void UpdateStudent(int id, string newName, string g1, string g2, string g3)
    {
        int index = SearchAndShowStudent(id, true);
        if (index == -1) return;

        if (!string.IsNullOrWhiteSpace(newName)) DiskIO.Names[index] = newName;
        
        if (double.TryParse(g1, out double v1)) DiskIO.Grades[index, 0] = v1;
        if (double.TryParse(g2, out double v2)) DiskIO.Grades[index, 1] = v2;
        if (double.TryParse(g3, out double v3)) DiskIO.Grades[index, 2] = v3;

        DiskIO.Averages[index] = (DiskIO.Grades[index, 0] + DiskIO.Grades[index, 1] + DiskIO.Grades[index, 2]) / 3.0;
        
        DiskIO.SaveToDisk();
        Console.WriteLine("Record updated.");
    }

    // Operation 5: Displaying all data in a structured format[cite: 1]
    public static void DisplayAll()
    {
        if (DiskIO.CurrentCount == 0) return;
        
        Console.WriteLine("\n{0,-5} | {1,-15} | {2,-7}", "ID", "Name", "Average");
        Console.WriteLine(new string('-', 35));
        for (int i = 0; i < DiskIO.CurrentCount; i++)
        {
            Console.WriteLine("{0,-5} | {1,-15} | {2,-7:F2}", DiskIO.Ids[i], DiskIO.Names[i], DiskIO.Averages[i]);
        }
    }

    // Operation 6: Calculating system-wide performance statistics[cite: 1]
    public static void ShowStatistics()
    {
        if (DiskIO.CurrentCount == 0) return;
        double total = 0;
        for (int i = 0; i < DiskIO.CurrentCount; i++) total += DiskIO.Averages[i];
        
        Console.WriteLine("\n--- Class Statistics ---");
        Console.WriteLine($"Total Students: {DiskIO.CurrentCount}");
        Console.WriteLine($"General Average: {total / DiskIO.CurrentCount:F2}");
        Console.WriteLine("------------------------");
    }
}