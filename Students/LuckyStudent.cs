using UniversityExam.Arrival;

namespace UniversityExam.Students;

public class LuckyStudent : StudentBase
{
    public LuckyStudent(string name, IArrivalStrategy arrivalStrategy)
        : base(name, StudentType.Lucky, arrivalStrategy)
    {
    }
}
