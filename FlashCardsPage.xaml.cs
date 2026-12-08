namespace StudyAppFinal;

public partial class FlashCardsPage : ContentPage
{
    private readonly List<string> questions = new();
    private readonly List<string> answers = new();
    private readonly List<Entry> questionEntries = new();
    private readonly List<Entry> answerEntries = new();
    private int currentCard;

    public FlashCardsPage()
    {
        InitializeComponent();
    }

    public FlashCardsPage(StudyPreset preset)
    {
        InitializeComponent();

        Title = $"{preset.Title} Flash Cards";
        questions.AddRange(preset.Questions.Select(question => question.Question));
        answers.AddRange(preset.Questions.Select(question => question.Answer));
        currentCard = 0;

        SetupPage.IsVisible = false;
        StudyPage.IsVisible = true;
        ShowCard();
    }

    private async void OnAddCardsClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(CardCountEntry.Text, out int number) || number < 1)
        {
            await DisplayAlert("Error", "Please enter a valid number.", "OK");
            return;
        }

        if (number > 50 - questionEntries.Count)
        {
            await DisplayAlert("Error", "You can have up to 50 cards in one session.", "OK");
            return;
        }

        for (int i = 0; i < number; i++)
        {
            var cardLabel = new Label { Text = $"Card {questionEntries.Count + 1}" };
            var question = new Entry { Placeholder = "Enter question" };
            var answer = new Entry { Placeholder = "Enter answer" };

            CardInputs.Children.Add(cardLabel);
            CardInputs.Children.Add(question);
            CardInputs.Children.Add(answer);
            questionEntries.Add(question);
            answerEntries.Add(answer);
        }

        CardCountEntry.Text = string.Empty;
        StartButton.IsVisible = true;
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (questionEntries.Count == 0)
        {
            await DisplayAlert("No cards", "Add at least one card before starting.", "OK");
            return;
        }

        questions.Clear();
        answers.Clear();

        for (int i = 0; i < questionEntries.Count; i++)
        {
            string question = questionEntries[i].Text?.Trim() ?? string.Empty;
            string answer = answerEntries[i].Text?.Trim() ?? string.Empty;

            if (question.Length == 0 || answer.Length == 0)
            {
                await DisplayAlert("Missing information", "Please fill in every question and answer.", "OK");
                return;
            }

            questions.Add(question);
            answers.Add(answer);
        }

        currentCard = 0;
        SetupPage.IsVisible = false;
        StudyPage.IsVisible = true;
        ShowCard();
    }

    private void ShowCard()
    {
        if (currentCard < 0 || currentCard >= questions.Count)
        {
            return;
        }

        CardNumberLabel.Text = $"Card {currentCard + 1} of {questions.Count}";
        QuestionLabel.Text = questions[currentCard];
        AnswerLabel.Text = string.Empty;
        AnswerLabel.IsVisible = false;
        ShowAnswerButton.IsVisible = true;
        NextButton.IsVisible = false;
    }

    private void OnShowAnswerClicked(object sender, EventArgs e)
    {
        if (currentCard < 0 || currentCard >= answers.Count)
        {
            return;
        }

        AnswerLabel.Text = answers[currentCard];
        AnswerLabel.IsVisible = true;
        ShowAnswerButton.IsVisible = false;
        NextButton.IsVisible = true;
    }

    private void OnNextClicked(object sender, EventArgs e)
    {
        if (questions.Count == 0)
        {
            return;
        }

        currentCard++;
        if (currentCard < questions.Count)
        {
            ShowCard();
            return;
        }

        StudyPage.IsVisible = false;
        FinishedPage.IsVisible = true;
    }

    private void OnAgainClicked(object sender, EventArgs e)
    {
        currentCard = 0;
        FinishedPage.IsVisible = false;
        StudyPage.IsVisible = true;
        ShowCard();
    }

    private void OnMoreCardsClicked(object sender, EventArgs e)
    {
        FinishedPage.IsVisible = false;
        SetupPage.IsVisible = true;
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
