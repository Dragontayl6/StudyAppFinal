namespace StudyAppFinal;

public sealed class StudyPreset
{
    public string Title { get; set; }

    public List<StudyQuestion> Questions { get; set; }

    public StudyPreset()
    {
        Title = string.Empty;
        Questions = new List<StudyQuestion>();
    }

    public StudyPreset(string title, IEnumerable<StudyQuestion> questions)
    {
        Title = title;
        Questions = questions.ToList();
    }
}
