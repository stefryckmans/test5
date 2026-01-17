
using BarkBuddy.Models;
using BarkBuddy.ViewModels;
using Microsoft.Maui.Controls;
using System.ComponentModel;

namespace BarkBuddy.Pages;

public partial class RegisterPage : ContentPage
{
	private RegisterViewModel _viewModel;
	private bool _isAnimating;
    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private async void OnSwitchPageButtonClicked(object sender, EventArgs e)
    {
        if (!IsButtonValid(sender)) { return; }

        bool isNext = ((Button)sender).Text == "Next";
        await AnimateVerticalStackLayout(isNext);
    }

    private bool IsButtonValid(object sender)
    {
        if (_isAnimating) { return false; }

        Button? button = (Button)sender;
        if (button == null) { return false; }

        _isAnimating = true;
        return true;
    }

	private async Task AnimateVerticalStackLayout(bool isNext)
	{
        int direction = isNext ? -1 : 1;

        await Task.WhenAll(
            registerStepContainer.FadeTo(0, 150, Easing.SinIn),
            registerStepContainer.TranslateTo(200 * direction, 0, 200, Easing.SinInOut)
            );

        if (isNext)
            _viewModel.NextCommand.Execute(null);
        else
            _viewModel.BackCommand.Execute(null);

        registerStepContainer.Opacity = 0;
        registerStepContainer.TranslationX = -200 * direction;

        await Task.WhenAll(

            registerStepContainer.FadeTo(1, 150, Easing.SinIn),
            registerStepContainer.TranslateTo(0, 0, 200, Easing.SinInOut)
            );

        _isAnimating = false;
    }
}