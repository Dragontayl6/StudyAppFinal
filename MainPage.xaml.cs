namespace StudyAppFinal;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnQuizClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new QuizPage());
    }

    private async void OnFlashCardsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FlashCardsPage());
    }

    private async void OnPresetsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PresetsPage());
    }
}
