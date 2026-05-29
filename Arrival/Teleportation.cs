namespace UniversityExam.Arrival;

public class Teleportation : IArrivalStrategy
{
    public string Arrive(string studentName)
        => $"{studentName} се телепортира право пред входа на университета.";
}
