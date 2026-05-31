using UniversityExam.Arrival;

namespace UniversityExam.Students;

public class Student : IStudent
{
    private IArrivalStrategy arrivalStrategy;

    public Student(string name, StudentType type, IArrivalStrategy arrivalStrategy)
    {
        Name = name;
        Type = type;
        Powers = string.Empty;
        this.arrivalStrategy = arrivalStrategy;
    }

    public string Name { get; }

    public StudentType Type { get; }

    public string Powers { get; }

    public string Arrive()
    {
        return arrivalStrategy.Arrive(Name);
    }
}
