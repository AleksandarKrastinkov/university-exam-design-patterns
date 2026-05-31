namespace UniversityExam.Arrival;

public class RunningAndJumping : IArrivalStrategy
{
    public string Arrive(string studentName)
    {
        return $"{studentName} пристига в университета тичайки и подскачайки.";
    }
}
