using UniversityExam.Students;

namespace UniversityExam.Superpowers;

public class Telepathy : SuperpowerDecorator
{
    public Telepathy(IStudent inner) : base(inner)
    {
    }

    public override string Powers
    {
        get
        {
            return CombinePowers("телепатия");
        }
    }
}
