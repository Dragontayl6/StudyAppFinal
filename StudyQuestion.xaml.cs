
namespace StudyAppFinal;

public class StudyQuestion
{
    public string Question { get; set; } = "";

    public string Answer { get; set; } = "";

    public List<string> Options { get; set; } = new List<string>();

    public StudyQuestion()
    {
    }

    public StudyQuestion(string question, string answer, List<string> options)
    {
        Question = question;
        Answer = answer;
        Options = options;
    }
}

