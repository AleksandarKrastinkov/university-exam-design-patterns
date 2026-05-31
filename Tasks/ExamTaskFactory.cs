using UniversityExam.Students;

namespace UniversityExam.Tasks;

public class ExamTaskFactory
{
    public IExamTask Create(StudentType type)
    {
        switch (type)
        {
            case StudentType.Prodigy:
                return new FunTask();
            case StudentType.FitnessFreak:
                return new IncomprehensibleTask();
            case StudentType.Lucky:
                return new EasyTask();
            default:
                throw new ArgumentException("Непознат тип студент.");
        }
    }
}
