using Microsoft.Maui.Handlers;

namespace BarkBuddy.Views.Register;

public partial class RegisterStep3View : ContentView
{
	public RegisterStep3View()
	{
		InitializeComponent();
	}

    private void FocusLocationPicker_Tapped(object sender, TappedEventArgs e)
    {
        locationPicker.Focus();
    }

    private async void FocusDatePicker(object sender, TappedEventArgs e)
    {
        birthdateDatePicker.Focus();

        #if ANDROID
                var handler = birthdateDatePicker.Handler as IDatePickerHandler;
                handler.PlatformView.PerformClick();
        #endif
    }
}