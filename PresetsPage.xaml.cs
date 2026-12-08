
namespace StudyAppFinal;

public partial class PresetsPage : ContentPage
{
    private List<StudyPreset> presets = new();
    private List<StudyPreset> customPresets = new();
    private readonly List<Entry[]> questionEntries = new();

    private readonly string studyMode;

    public PresetsPage(string mode = "Both")
    {
        InitializeComponent();

        studyMode = mode;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        presets = PresetData.GetPresets();

        customPresets = await PresetStorage.LoadPresets();

        presets.AddRange(customPresets);

        ShowPresets();
    }

    // Show all available presets
    private void ShowPresets()
    {
        PresetList.Children.Clear();

        // Show built-in presets without a remove button
        List<StudyPreset> builtInPresets = PresetData.GetPresets();

        foreach (StudyPreset preset in builtInPresets)
        {
            Button presetButton = new Button
            {
                Text = preset.Title,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            presetButton.Clicked += async (sender, e) =>
            {
                await OpenPreset(preset);
            };

            PresetList.Children.Add(presetButton);
        }

        // Show custom presets with a remove button
        foreach (StudyPreset preset in customPresets)
        {
            HorizontalStackLayout presetRow =
                new HorizontalStackLayout
                {
                    Spacing = 10
                };

            Button presetButton = new Button
            {
                Text = preset.Title,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            presetButton.Clicked += async (sender, e) =>
            {
                await OpenPreset(preset);
            };

            Button removeButton = new Button
            {
                Text = "Remove",
                BackgroundColor = Colors.DarkRed,
                TextColor = Colors.White
            };

            removeButton.Clicked += async (sender, e) =>
            {
                bool answer = await DisplayAlert(
                    "Remove Preset",
                    "Are you sure you want to delete " + preset.Title + "?",
                    "Yes",
                    "No");

                if (answer)
                {
                    await RemovePreset(preset);
                }
            };

            presetRow.Children.Add(presetButton);
            presetRow.Children.Add(removeButton);

            PresetList.Children.Add(presetRow);
        }
    }

    // Add another question to the preset
    private void OnAddQuestionClicked(object sender, EventArgs e)
    {
        Entry question = new Entry
        {
            Placeholder = "Question"
        };

        Entry answer = new Entry
        {
            Placeholder = "Correct answer"
        };

        Entry wrong1 = new Entry
        {
            Placeholder = "Wrong answer 1"
        };

        Entry wrong2 = new Entry
        {
            Placeholder = "Wrong answer 2"
        };

        Entry wrong3 = new Entry
        {
            Placeholder = "Wrong answer 3"
        };

        Label label = new Label
        {
            Text = "Question " + (questionEntries.Count + 1),
            FontSize = 18
        };

        QuestionInputs.Children.Add(label);
        QuestionInputs.Children.Add(question);
        QuestionInputs.Children.Add(answer);
        QuestionInputs.Children.Add(wrong1);
        QuestionInputs.Children.Add(wrong2);
        QuestionInputs.Children.Add(wrong3);

        questionEntries.Add(new Entry[]
        {
            question, answer, wrong1, wrong2, wrong3
        });
    }

    // Save the new preset
    private async void OnSavePresetClicked(object sender, EventArgs e)
    {
        string name = PresetNameEntry.Text;

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Error", "Please enter a preset name.", "OK");
            return;
        }

        if (questionEntries.Count == 0)
        {
            await DisplayAlert("Error", "Please add at least one question.", "OK");
            return;
        }

        StudyPreset newPreset = new StudyPreset(
            name,
            new List<StudyQuestion>());

        foreach (Entry[] entries in questionEntries)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(entries[i].Text))
                {
                    await DisplayAlert(
                        "Missing Information",
                        "Please fill in every question and answer.",
                        "OK");

                    return;
                }
            }

            List<string> options = new List<string>
            {
                entries[1].Text,
                entries[2].Text,
                entries[3].Text,
                entries[4].Text
            };

            newPreset.Questions.Add(
                new StudyQuestion(
                    entries[0].Text,
                    entries[1].Text,
                    options));
        }

        // Add the new preset to the saved presets
        List<StudyPreset> savedPresets =
            await PresetStorage.LoadPresets();

        savedPresets.Add(newPreset);

        await PresetStorage.SavePresets(savedPresets);

        await DisplayAlert(
            "Saved",
            "Your preset has been saved!",
            "OK");

        PresetNameEntry.Text = "";

        QuestionInputs.Children.Clear();
        questionEntries.Clear();

        ShowPresets();
    }

    // Open the selected preset
    private async Task OpenPreset(StudyPreset preset)
    {
        if (studyMode == "Quiz")
        {
            await Navigation.PushAsync(new QuizPage(preset));
        }
        else if (studyMode == "Flash Cards")
        {
            await Navigation.PushAsync(new FlashCardsPage(preset));
        }
        else
        {
            string choice = await DisplayActionSheet(
                "How would you like to study?",
                "Cancel",
                null,
                "Flash Cards",
                "Quiz");

            if (choice == "Flash Cards")
            {
                await Navigation.PushAsync(new FlashCardsPage(preset));
            }
            else if (choice == "Quiz")
            {
                await Navigation.PushAsync(new QuizPage(preset));
            }
        }
    }
    private async Task RemovePreset(StudyPreset preset)
    {
        customPresets.Remove(preset);

        await PresetStorage.SavePresets(customPresets);

        presets = PresetData.GetPresets();
        presets.AddRange(customPresets);

        ShowPresets();

        await DisplayAlert(
            "Removed",
            "The preset has been deleted.",
            "OK");
    }
}
