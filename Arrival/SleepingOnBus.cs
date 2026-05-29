namespace UniversityExam.Arrival;

public class SleepingOnBus : IArrivalStrategy
{
    public string Arrive(string studentName)
        => $"{studentName} пристига в университета след дрямка в автобуса.";
}
