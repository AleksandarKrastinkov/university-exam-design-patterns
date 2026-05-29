using UniversityExam.Students;

namespace UniversityExam.Tasks;

public class ExamTaskFactory
{
    public IExamTask Create(StudentType type) => type switch
    {
        StudentType.Prodigy => new FunTask(),
        StudentType.FitnessFreak => new IncomprehensibleTask(),
        StudentType.Lucky => new EasyTask(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Непознат тип студент.")
    };
}
