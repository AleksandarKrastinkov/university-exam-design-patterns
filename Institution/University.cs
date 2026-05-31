using UniversityExam.Students;
using UniversityExam.Tasks;

namespace UniversityExam.Institution;

public class University
{
    private static University? instance;

    private ExamTaskFactory taskFactory;

    private University()
    {
        taskFactory = new ExamTaskFactory();
        Name = "Единственият и неповторим Университет";
    }

    public static University Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new University();
            }

            return instance;
        }
    }

    public string Name { get; }

    public void ConductExam(IStudent student)
    {
        Console.WriteLine(student.Arrive());

        string typeName = GetTypeName(student.Type);
        Console.WriteLine($"Системата разпознава {student.Name} като {typeName}.");

        IExamTask task = taskFactory.Create(student.Type);
        Console.WriteLine($"Назначена задача: {task.Title} — {task.Description}");

        string powers = student.Powers;
        if (string.IsNullOrEmpty(powers))
        {
            powers = "няма суперсили";
        }

        Console.WriteLine($"Суперсили по време на контролното: {powers}.");
        Console.WriteLine();
    }

    private string GetTypeName(StudentType type)
    {
        switch (type)
        {
            case StudentType.Prodigy:
                return "вундеркинд";
            case StudentType.FitnessFreak:
                return "фитнес маниак";
            case StudentType.Lucky:
                return "късметлия";
            default:
                return "непознат тип";
        }
    }
}
