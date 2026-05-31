namespace UniversityExam.Tasks;

public class FunTask : IExamTask
{
    public FunTask()
    {
        Title = "забавна задача";
        Description = "Измислете игра, която прави целия изпит приятен за потока.";
    }

    public string Title { get; }

    public string Description { get; }
}
