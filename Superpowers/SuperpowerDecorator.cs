using UniversityExam.Students;

namespace UniversityExam.Superpowers;

public abstract class SuperpowerDecorator : IStudent
{
    private IStudent inner;

    protected SuperpowerDecorator(IStudent inner)
    {
        this.inner = inner;
        Name = inner.Name;
        Type = inner.Type;
    }

    public string Name { get; }

    public StudentType Type { get; }

    public abstract string Powers { get; }

    public string Arrive()
    {
        return inner.Arrive();
    }

    protected string CombinePowers(string newPower)
    {
        if (string.IsNullOrEmpty(inner.Powers))
        {
            return newPower;
        }

        return inner.Powers + ", " + newPower;
    }
}
