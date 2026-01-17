using Microsoft.Maui.Handlers;

namespace BarkBuddy.Views.Register;

public partial class RegisterStep5View : ContentView
{
	public RegisterStep5View()
	{
		InitializeComponent();
	}


    private async void FocusBreedPicker_Tapped(object sender, TappedEventArgs e)
    {
        breedPicker.Focus();
    }

    private async void FocusGenderPicker_Tapped(object sender, TappedEventArgs e)
    {
        genderPicker.Focus();
    }

    private async void FocusVaccinatedPicker_Tapped(object sender, TappedEventArgs e)
    {
        vaccinatedPicker.Focus();
    }

    private async void FocusSiblingsPicker_Tapped(object sender, TappedEventArgs e)
    {
        siblingsPicker.Focus();
    }

    private async void FocusSizePicker_Tapped(object sender, TappedEventArgs e)
    {
        sizePicker.Focus();
    }

    private async void FocusDatePicker(object sender, TappedEventArgs e)
    {
        birthdateDatePicker.Focus();
    }
}