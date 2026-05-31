namespace UniversityExam.Arrival;

public class Teleportation : IArrivalStrategy
{
    public string Arrive(string studentName)
    {
        return $"{studentName} се телепортира право пред входа на университета.";
    }
}
