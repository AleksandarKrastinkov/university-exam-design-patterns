using UniversityExam.Students;

namespace UniversityExam.Superpowers;

public class SuperConcentration : SuperpowerDecorator
{
    public SuperConcentration(IStudent inner) : base(inner)
    {
    }

    public override string Powers
    {
        get
        {
            return CombinePowers("свръхконцентрация");
        }
    }
}
