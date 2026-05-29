namespace UniversityExam.Arrival;

public class RunningAndJumping : IArrivalStrategy
{
    public string Arrive(string studentName)
        => $"{studentName} пристига в университета тичайки и подскачайки.";
}
