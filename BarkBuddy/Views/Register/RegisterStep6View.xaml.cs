using BarkBuddy.ViewModels;

namespace BarkBuddy.Views.Register;

public partial class RegisterStep6View : ContentView
{
    public RegisterStep6View()
    {
        InitializeComponent();
    }

    private async void FocusKidsPicker_Tapped(object sender, TappedEventArgs e)
    {
        kidsPicker.Focus();
    }

    private async void FocusAnimalPicker_Tapped(object sender, TappedEventArgs e)
    {
        animalPicker.Focus();
    }

    private async void FocusEnergyPicker_Tapped(object sender, TappedEventArgs e)
    {
        dogEnergyPicker.Focus();
    }
}