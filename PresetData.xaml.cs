namespace StudyAppFinal;

public static class PresetData
{
    public static List<StudyPreset> GetPresets()
    {
        return new List<StudyPreset>
        {
            new StudyPreset("General Knowledge", new[]
            {
                new StudyQuestion("What is the largest planet in our solar system?", "Jupiter", new List<string> { "Mars", "Jupiter", "Earth", "Venus" }),
                new StudyQuestion("How many continents are there?", "7", new List<string> { "5", "6", "7", "8" }),
                new StudyQuestion("What is the fastest land animal?", "Cheetah", new List<string> { "Lion", "Horse", "Cheetah", "Tiger" })
            }),
            new StudyPreset("Computer Basics", new[]
            {
                new StudyQuestion("What does CPU stand for?", "Central Processing Unit", new List<string> { "Computer Personal Unit", "Central Processing Unit", "Central Program Utility", "Computer Processing User" }),
                new StudyQuestion("Which of these is an operating system?", "Windows", new List<string> { "Google", "Windows", "Intel", "NVIDIA" }),
                new StudyQuestion("What does RAM do?", "Temporarily stores data for quick access", new List<string> { "Permanently stores files", "Connects to the internet", "Temporarily stores data for quick access", "Displays images" })
            }),
            new StudyPreset("Game Development", new[]
            {
                new StudyQuestion("Which language is commonly used for Unity scripting?", "C#", new List<string> { "Python", "Java", "C#", "Ruby" }),
                new StudyQuestion("What is a game engine used for?", "Creating and running game content", new List<string> { "Editing spreadsheets", "Creating and running game content", "Sending emails", "Browsing websites" })
            })
        };
    }
}
