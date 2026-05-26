using weta;

namespace weta;

public partial class MainPage : ContentPage
{
    string selectedAnimal = "";

    public MainPage()
    {
        InitializeComponent();
    }

    private void wiek_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        ageLabel.Text = ((int)wiek.Value).ToString();
    }

    private void AnimalPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        selectedAnimal = animalPicker.SelectedItem.ToString();

        if (selectedAnimal == "Pies")
        {
            wiek.Maximum = 18;
        }
        else if (selectedAnimal == "Kot")
        {
            wiek.Maximum = 20;
        }
        else if (selectedAnimal == "Świnka morska")
        {
            wiek.Maximum = 9;
        }

        wiek.Value = 0;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        string owner = owner1.Text;
        string age = ageLabel.Text;
        string purpose = cel.Text;
        string time = visitTime.Time?.ToString(@"hh\:mm");

        resultLabel.Text =
            owner + ", " +
            selectedAnimal + ", " +
            age + ", " +
            purpose + ", " +
            time;
    }
}