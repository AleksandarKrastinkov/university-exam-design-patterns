using UniversityExam.Arrival;

namespace UniversityExam.Students;

public abstract class StudentBase : IStudent
{
    private readonly IArrivalStrategy arrivalStrategy;

    protected StudentBase(string name, StudentType type, IArrivalStrategy arrivalStrategy)
    {
        Name = name;
        Type = type;
        this.arrivalStrategy = arrivalStrategy;
    }

    public string Name { get; }

    public StudentType Type { get; }

    public virtual string Powers => string.Empty;

    public string Arrive() => arrivalStrategy.Arrive(Name);
}
