using MauiIcons.Core;
using BarkBuddy.ViewModels;

namespace BarkBuddy.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;

		_ = new MauiIcon();
	}
}