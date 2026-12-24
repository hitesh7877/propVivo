
using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1: Filter
        Console.WriteLine("\n=== QUERY 1: FILTER ===");
        PrintStudents(studentService.FilterData());

        // Query 2: Multiple Conditions
        Console.WriteLine("\n=== QUERY 2: MULTIPLE CONDITIONS ===");
        PrintStudents(studentService.FilterByMultipleConditions());

        // Query 3: Select
        Console.WriteLine("\n=== QUERY 3: SELECT ===");
        foreach (var name in studentService.SelectNames())
            Console.WriteLine(name);

        // Query 4: Projection
        Console.WriteLine("\n=== QUERY 4: PROJECTION ===");
        foreach (var item in studentService.StudentSummary())
            Console.WriteLine($"{item.FullName} - Honors: {item.IsHonors}");

        // Query 5: Sorting
        Console.WriteLine("\n=== QUERY 5: SORTING ===");
        PrintStudents(studentService.SortByDepartment());

        // Query 6: Multi-level Sorting
        Console.WriteLine("\n=== QUERY 6: MULTI-LEVEL SORTING ===");
        PrintStudents(studentService.MultilevelSorting());

        // Query 7: Pagination
        Console.WriteLine("\n=== QUERY 7: PAGINATION ===");
        PrintStudents(studentService.Pagination());

        // Query 8: FirstOrDefault
        Console.WriteLine("\n=== QUERY 8: FIRST OR DEFAULT ===");
        var civilStudent = studentService.SafeSingleTimeRetrieval();

        Console.WriteLine(
            civilStudent?.Name ?? "No CIVIL student found.");

        // Query 9: First
        Console.WriteLine("\n=== QUERY 9: FIRST ===");
        Console.WriteLine(studentService.GetFirstStudent().Name);

        // Query 10: Any and All
        Console.WriteLine("\n=== QUERY 10: ANY AND ALL ===");
        var conditions = studentService.CheckStudentConditions();

        Console.WriteLine($"Any CS student: {conditions.AnyCS}");
        Console.WriteLine($"All GPA above 5: {conditions.AllAboveFive}");

        // Query 11: Aggregations
        Console.WriteLine("\n=== QUERY 11: AGGREGATIONS ===");
        var aggregation = studentService.BasicAggregations();

        Console.WriteLine($"Total CS Students: {aggregation.TotalCS}");
        Console.WriteLine($"Average GPA: {aggregation.AverageGPA:F2}");
        Console.WriteLine($"Highest GPA: {aggregation.HighestGPA}");
        Console.WriteLine($"Lowest GPA: {aggregation.LowestGPA}");

        // Query 12: Distinct
        Console.WriteLine("\n=== QUERY 12: DISTINCT ===");
        foreach (var department in studentService.RemoveDuplicates())
            Console.WriteLine(department);

        // Query 13: GroupBy
        Console.WriteLine("\n=== QUERY 13: GROUP BY ===");
        foreach (var group in studentService.GroupingData())
        {
            Console.WriteLine(
                $"Department: {group.Department}, " +
                $"Total: {group.TotalStudents}, " +
                $"Average GPA: {group.AverageGPA}");
        }

        // Query 14: Inner Join
        Console.WriteLine("\n=== QUERY 14: INNER JOIN ===");
        foreach (var course in studentService.InnerJoin())
        {
            Console.WriteLine(
                $"{course.StudentName} - {course.CourseName}");
        }

        // Query 15: SelectMany
        Console.WriteLine("\n=== QUERY 15: SELECT MANY ===");
        foreach (var skill in studentService.FlattingNestedCollections())
            Console.WriteLine(skill);
    }

    static void PrintStudents(List<StudentService.Student> students)
    {
        foreach (var s in students)
        {
            Console.WriteLine(
                $"{s.Id} - {s.Name} - {s.Department} - GPA: {s.GPA}");
        }
    }
}

public class StudentService
{
    // Student record
    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA);

    // Course Enrollment record
    public record CourseEnrollment(
        int StudentId,
        string CourseName);

    // Query 13 DTO
    public record StudentGroupingData(
        string Department,
        int TotalStudents,
        decimal AverageGPA);

    // Query 14 DTO
    public record StudentCourse(
        string StudentName,
        string CourseName);

    // Query 15 DTO
    public record StudentSkills(
        string Name,
        List<string> Skills);

    // Query 4 result record
    public record StudentSummaryData(
        string FullName,
        bool IsHonors);

    // Shared student data
    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        };
    }

    // Course enrollment data
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    // Query 1: Filter
    public List<Student> FilterData()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    // Query 2: Multiple Conditions
    public List<Student> FilterByMultipleConditions()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .ToList();
    }

    // Query 3: Select
    public List<string> SelectNames()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Name)
            .ToList();
    }

    // Query 4: Projection
    public List<StudentSummaryData> StudentSummary()
    {
        var students = GetStudents();

        return students
            .Select(s => new StudentSummaryData(
                s.Name.ToUpper(),
                s.GPA >= 8.5))
            .ToList();
    }

    // Query 5: Sorting
    public List<Student> SortByDepartment()
    {
        var students = GetStudents();

        return students
            .OrderBy(s => s.Department)
            .ToList();
    }

    // Query 6: Multi-level Sorting
    public List<Student> MultilevelSorting()
    {
        var students = GetStudents();

        return students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }

    // Query 7: Pagination
    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }

    // Query 8: FirstOrDefault
    public Student? SafeSingleTimeRetrieval()
    {
        var students = GetStudents();

        return students.FirstOrDefault(
            s => s.Department == "CIVIL");
    }

    // Query 9: First
    public Student GetFirstStudent()
    {
        var students = GetStudents();

        return students.First();
    }

    // Query 10: Any and All
    public (bool AnyCS, bool AllAboveFive) CheckStudentConditions()
    {
        var students = GetStudents();

        return (
            students.Any(s => s.Department == "CS"),
            students.All(s => s.GPA > 5)
        );
    }

    // Query 11: Basic Aggregations
    public (
        int TotalCS,
        double AverageGPA,
        double HighestGPA,
        double LowestGPA
    ) BasicAggregations()
    {
        var students = GetStudents();

        return (
            students.Count(s => s.Department == "CS"),
            students.Average(s => s.GPA),
            students.Max(s => s.GPA),
            students.Min(s => s.GPA)
        );
    }

    // Query 12: Remove Duplicates
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }

    // Query 13: GroupBy
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return students
            .GroupBy(s => s.Department)
            .Select(group => new StudentGroupingData(
                group.Key,
                group.Count(),
                Convert.ToDecimal(
                    Math.Round(group.Average(s => s.GPA), 2)
                )
            ))
            .ToList();
    }

    // Query 14: Inner Join
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        return students.Join(
            enrollments,
            student => student.Id,
            enrollment => enrollment.StudentId,
            (student, enrollment) =>
                new StudentCourse(
                    student.Name,
                    enrollment.CourseName))
            .ToList();
    }

    // Query 15: SelectMany
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<StudentSkills>
        {
            new("Aarav", new List<string> { "C#", "SQL" }),
            new("Priya", new List<string> { "Python", "C#", "Docker" })
        };

        return studentSkills
            .SelectMany(s => s.Skills)
            .Distinct()
            .ToList();
    }
}
