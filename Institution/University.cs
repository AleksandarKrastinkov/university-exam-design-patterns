using UniversityExam.Students;
using UniversityExam.Tasks;

namespace UniversityExam.Institution;

public sealed class University
{
    private static readonly University instance = new();

    private readonly ExamTaskFactory taskFactory = new();

    private University()
    {
    }

    public static University Instance => instance;

    public string Name => "Единственият и неповторим Университет";

    public void ConductExam(IStudent student)
    {
        Console.WriteLine(student.Arrive());
        Console.WriteLine($"Системата разпознава {student.Name} като {TypeName(student.Type)}.");

        IExamTask task = taskFactory.Create(student.Type);
        Console.WriteLine($"Назначена задача: {task.Title} — {task.Description}");

        string powers = string.IsNullOrEmpty(student.Powers) ? "няма суперсили" : student.Powers;
        Console.WriteLine($"Суперсили по време на контролното: {powers}.");
        Console.WriteLine();
    }

    private static string TypeName(StudentType type) => type switch
    {
        StudentType.Prodigy => "вундеркинд",
        StudentType.FitnessFreak => "фитнес маниак",
        StudentType.Lucky => "късметлия",
        _ => "непознат тип"
    };
}
