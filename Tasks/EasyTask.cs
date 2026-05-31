namespace UniversityExam.Tasks;

public class EasyTask : IExamTask
{
    public EasyTask()
    {
        Title = "лесна задача";
        Description = "Съберете 2 и 2 и оградете отговора.";
    }

    public string Title { get; }

    public string Description { get; }
}
