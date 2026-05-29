using UniversityExam.Students;

namespace UniversityExam.Superpowers;

public abstract class SuperpowerDecorator : IStudent
{
    private readonly IStudent inner;

    protected SuperpowerDecorator(IStudent inner)
    {
        this.inner = inner;
    }

    public string Name => inner.Name;

    public StudentType Type => inner.Type;

    public string Arrive() => inner.Arrive();

    public abstract string Powers { get; }

    protected string Combine(string power)
        => string.IsNullOrEmpty(inner.Powers) ? power : $"{inner.Powers}, {power}";
}
