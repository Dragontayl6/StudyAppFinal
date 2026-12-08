namespace StudyAppFinal;

public partial class QuizPage : ContentPage
{
    private readonly List<StudyQuestion> questions = new();
    private readonly List<Entry[]> questionEntries = new();
    private int currentQuestion;
    private int score;
    private string quizName = "My Quiz";

    public QuizPage()
    {
        InitializeComponent();

        ChoiceArea.IsVisible = true;
        PresetArea.IsVisible = false;
        CreateQuizArea.IsVisible = false;
        QuizArea.IsVisible = false;
        ResultsArea.IsVisible = false;
    }

    public QuizPage(StudyPreset preset)
    {
        InitializeComponent();

        quizName = preset.Title;
        Title = quizName;
        questions.AddRange(preset.Questions);
        ShowQuizArea();
        ShowQuestion();
    }

    private void OnPresetQuizClicked(object sender, EventArgs e)
    {
        ChoiceArea.IsVisible = false;
        PresetArea.IsVisible = true;
        CreateQuizArea.IsVisible = false;
        QuizArea.IsVisible = false;
        ResultsArea.IsVisible = false;

        PresetList.Children.Clear();
        foreach (StudyPreset preset in PresetData.GetPresets())
        {
            var button = new Button { Text = preset.Title };
            button.Clicked += async (_, _) => await StartPresetQuiz(preset);
            PresetList.Children.Add(button);
        }
    }

    private void OnMakeOwnQuizClicked(object sender, EventArgs e)
    {
        ChoiceArea.IsVisible = false;
        PresetArea.IsVisible = false;
        CreateQuizArea.IsVisible = true;
        QuizArea.IsVisible = false;
        ResultsArea.IsVisible = false;
    }

    private void OnAddQuestionClicked(object sender, EventArgs e)
    {
        var question = new Entry { Placeholder = "Enter question" };
        var answer = new Entry { Placeholder = "Correct answer" };
        var wrong1 = new Entry { Placeholder = "Wrong answer 1" };
        var wrong2 = new Entry { Placeholder = "Wrong answer 2" };
        var wrong3 = new Entry { Placeholder = "Wrong answer 3" };

        QuizInputs.Children.Add(new Label
        {
            Text = $"Question {questionEntries.Count + 1}",
            FontSize = 18
        });
        QuizInputs.Children.Add(question);
        QuizInputs.Children.Add(answer);
        QuizInputs.Children.Add(wrong1);
        QuizInputs.Children.Add(wrong2);
        QuizInputs.Children.Add(wrong3);

        questionEntries.Add(new[] { question, answer, wrong1, wrong2, wrong3 });
    }

    private async void OnStartQuizClicked(object sender, EventArgs e)
    {
        if (questionEntries.Count == 0)
        {
            await DisplayAlert("Error", "Please add at least one question.", "OK");
            return;
        }

        questions.Clear();
        quizName = string.IsNullOrWhiteSpace(QuizNameEntry.Text)
            ? "My Quiz"
            : QuizNameEntry.Text.Trim();

        foreach (Entry[] entries in questionEntries)
        {
            string[] values = entries.Select(entry => entry.Text?.Trim() ?? string.Empty).ToArray();
            if (values.Any(string.IsNullOrWhiteSpace))
            {
                await DisplayAlert("Missing information", "Please fill in every question and answer.", "OK");
                return;
            }

            questions.Add(new StudyQuestion(
                values[0],
                values[1],
                new List<string> { values[1], values[2], values[3], values[4] }));
        }

        Title = quizName;
        currentQuestion = 0;
        score = 0;
        ShowQuizArea();
        ShowQuestion();
    }

    private async Task StartPresetQuiz(StudyPreset preset)
    {
        questions.Clear();
        questions.AddRange(preset.Questions);
        quizName = preset.Title;
        Title = $"{quizName} Quiz";
        currentQuestion = 0;
        score = 0;
        ShowQuizArea();
        ShowQuestion();
        await Task.CompletedTask;
    }

    private void ShowQuizArea()
    {
        ChoiceArea.IsVisible = false;
        PresetArea.IsVisible = false;
        CreateQuizArea.IsVisible = false;
        QuizArea.IsVisible = true;
        ResultsArea.IsVisible = false;
    }

    private void ShowQuestion()
    {
        if (questions.Count == 0 || currentQuestion < 0 || currentQuestion >= questions.Count)
        {
            return;
        }

        StudyQuestion question = questions[currentQuestion];
        if (question.Options.Count < 4)
        {
            FeedbackLabel.Text = "This question does not have four answer choices.";
            return;
        }

        QuestionNumberLabel.Text = $"Question {currentQuestion + 1} of {questions.Count}";
        QuestionLabel.Text = question.Question;
        Option1Button.Text = question.Options[0];
        Option2Button.Text = question.Options[1];
        Option3Button.Text = question.Options[2];
        Option4Button.Text = question.Options[3];
        Option1Button.IsEnabled = true;
        Option2Button.IsEnabled = true;
        Option3Button.IsEnabled = true;
        Option4Button.IsEnabled = true;
        FeedbackLabel.Text = string.Empty;
        NextButton.IsVisible = false;
    }

    private async void OnOptionClicked(object sender, EventArgs e)
    {
        if (sender is not Button selectedButton || currentQuestion >= questions.Count)
        {
            return;
        }

        bool correct = selectedButton.Text == questions[currentQuestion].Answer;
        if (correct)
        {
            score++;
            FeedbackLabel.Text = "Correct!";
        }
        else
        {
            FeedbackLabel.Text = $"Not quite. The answer was {questions[currentQuestion].Answer}";
        }

        Option1Button.IsEnabled = false;
        Option2Button.IsEnabled = false;
        Option3Button.IsEnabled = false;
        Option4Button.IsEnabled = false;
        NextButton.IsVisible = true;
        await Task.CompletedTask;
    }

    private void OnNextClicked(object sender, EventArgs e)
    {
        currentQuestion++;
        if (currentQuestion < questions.Count)
        {
            ShowQuestion();
            return;
        }

        QuizArea.IsVisible = false;
        ResultsArea.IsVisible = true;
        ScoreLabel.Text = $"You got {score} out of {questions.Count} correct!";
    }

    private void OnTryAgainClicked(object sender, EventArgs e)
    {
        currentQuestion = 0;
        score = 0;
        QuizArea.IsVisible = true;
        ResultsArea.IsVisible = false;
        ShowQuestion();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        ChoiceArea.IsVisible = true;
        PresetArea.IsVisible = false;
        CreateQuizArea.IsVisible = false;
        QuizArea.IsVisible = false;
        ResultsArea.IsVisible = false;
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
