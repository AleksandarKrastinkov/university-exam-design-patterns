using UniversityExam.Arrival;

namespace UniversityExam.Students;

public class Prodigy : StudentBase
{
    public Prodigy(string name, IArrivalStrategy arrivalStrategy)
        : base(name, StudentType.Prodigy, arrivalStrategy)
    {
    }
}
