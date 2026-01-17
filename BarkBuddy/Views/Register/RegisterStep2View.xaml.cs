using System.ComponentModel;
using System.Threading.Tasks;

namespace BarkBuddy.Views.Register;

public partial class RegisterStep2View : ContentView
{
	public RegisterStep2View()
	{
		InitializeComponent();
        uploadImageLayout.PropertyChanged += UploadImageLayout_PropertyChanged;
    }

    private async void UploadImageLayout_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(uploadImageLayout.IsVisible) && uploadImageLayout.IsVisible)
        {
            buttonFlexLayout.Scale = 0;
            await buttonFlexLayout.ScaleTo(1, 300, Easing.BounceOut);
        }
    }

    private void OpenImagePickerOptionOnClicked(object sender, EventArgs e)
	{
		uploadImageLayout.IsVisible = !uploadImageLayout.IsVisible;
    }

    private async void ChoosePictureFile(object sender, EventArgs e)
    {
        FileResult? result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
        {
            Title = "Select a picture to upload"
        });

        if (result != null)
        {

        }
    }

    private async void CapturePicture(object sender, EventArgs e)
    {
        await MediaPicker.CapturePhotoAsync(new MediaPickerOptions
        {
            Title = "Select a picture to upload"
        });
    }
}