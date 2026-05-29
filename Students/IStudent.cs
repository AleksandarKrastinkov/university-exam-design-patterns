namespace UniversityExam.Students;

public interface IStudent
{
    string Name { get; }

    StudentType Type { get; }

    string Powers { get; }

    string Arrive();
}
