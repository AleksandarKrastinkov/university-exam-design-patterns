namespace UniversityExam.Tasks;

public class IncomprehensibleTask : IExamTask
{
    public IncomprehensibleTask()
    {
        Title = "непонятна задача";
        Description = "Докажете, че P = NP, докато правите лицеви опори.";
    }

    public string Title { get; }

    public string Description { get; }
}
