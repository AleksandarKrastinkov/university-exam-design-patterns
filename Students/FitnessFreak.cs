using UniversityExam.Arrival;

namespace UniversityExam.Students;

public class FitnessFreak : StudentBase
{
    public FitnessFreak(string name, IArrivalStrategy arrivalStrategy)
        : base(name, StudentType.FitnessFreak, arrivalStrategy)
    {
    }
}
