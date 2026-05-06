using System;
using System.IO;

// This class handles data persistence and memory storage
// Static members are used to maintain a procedural structure
public static class DiskIO
{
    private const string FilePath = "students_data.txt";
    public const int MaxStudents = 100;
    private const int NumSubjects = 3;

    // Parallel Arrays for data storage as per procedural programming standards[cite: 1]
    public static string[] Names = new string[MaxStudents];
    public static int[] Ids = new int[MaxStudents];
    
    // 2D Array: Rows represent Students, Columns represent Subjects[cite: 1]
    public static double[,] Grades = new double[MaxStudents, NumSubjects];
    public static double[] Averages = new double[MaxStudents];
    public static int CurrentCount = 0;

    // Ensures the data file exists and synchronizes memory at startup
    public static void InitializeProject()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
            }
            LoadFromDisk();
        }
        catch (Exception ex)
        {
            Console.WriteLine("System Error: Initialization failed. " + ex.Message);
        }
    }

    // Parses raw text data from disk into parallel arrays
    private static void LoadFromDisk()
    {
        if (!File.Exists(FilePath)) return;

        try
        {
            using (StreamReader reader = new StreamReader(FilePath))
            {
                string? line;
                CurrentCount = 0;

                while ((line = reader.ReadLine()) != null && CurrentCount < MaxStudents)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Data structure: ID;Name;Grade1;Grade2;Grade3;Average
                    string[] parts = line.Split(';');
                    
                    if (parts.Length == 6)
                    {
                        // Concurrent parsing of multiple data types
                        bool idOk = int.TryParse(parts[0], out int id);
                        bool g1Ok = double.TryParse(parts[2], out double g1);
                        bool g2Ok = double.TryParse(parts[3], out double g2);
                        bool g3Ok = double.TryParse(parts[4], out double g3);
                        bool avgOk = double.TryParse(parts[5], out double avg);

                        if (idOk && g1Ok && g2Ok && g3Ok && avgOk)
                        {
                            Ids[CurrentCount] = id;
                            Names[CurrentCount] = parts[1];
                            Grades[CurrentCount, 0] = g1;
                            Grades[CurrentCount, 1] = g2;
                            Grades[CurrentCount, 2] = g3;
                            Averages[CurrentCount] = avg;
                            CurrentCount++;
                        }
                    }
                }
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("IO Read Error: " + ex.Message);
        }
    }

    // Serializes current memory state into a semicolon-separated text file[cite: 1]
    public static void SaveToDisk()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                for (int i = 0; i < CurrentCount; i++)
                {
                    string subjectsData = $"{Grades[i, 0]};{Grades[i, 1]};{Grades[i, 2]}";
                    writer.WriteLine($"{Ids[i]};{Names[i]};{subjectsData};{Averages[i]}");
                }
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("IO Save Error: " + ex.Message);
        }
    }
}