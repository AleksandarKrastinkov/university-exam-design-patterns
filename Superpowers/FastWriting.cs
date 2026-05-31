using UniversityExam.Students;

namespace UniversityExam.Superpowers;

public class FastWriting : SuperpowerDecorator
{
    public FastWriting(IStudent inner) : base(inner)
    {
    }

    public override string Powers
    {
        get
        {
            return CombinePowers("бързопис");
        }
    }
}
