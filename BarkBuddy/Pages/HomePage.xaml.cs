using BarkBuddy.ViewModels;
using System.ComponentModel;
using BarkBuddy.Models;

namespace BarkBuddy.Pages;

public partial class HomePage : ContentPage
{
	private HomePageViewModel _viewModel;
	private IServiceProvider _services;
	public HomePage(HomePageViewModel viewModel, IServiceProvider services)
	{
		InitializeComponent();
		BindingContext = viewModel;
		_viewModel = viewModel;
		_services = services;

		_viewModel.PropertyChanged += OnTabChanged;
		contentView.Content = (View)_services.GetRequiredService(viewModel.ActiveTab.ViewType);
	}

	void OnTabChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(HomePageViewModel.ActiveTab))
		{
			var k = (HomePageViewModel)BindingContext;
			contentView.Content = (View)_services.GetRequiredService(k.ActiveTab.ViewType);
		}
	}

    private async void OnTabTapped(object sender, TappedEventArgs e)
    {
		var tabItem = e.Parameter as TabItem;
		VisualElement tab = sender as VisualElement;

		await Task.WhenAll(
			tab.ScaleTo(0.90, 150, Easing.SinInOut),
			viewContainerVerticalStackLayout.FadeTo(0, 150, Easing.SinInOut)
			);

		viewContainerVerticalStackLayout.Opacity = 0;
		_viewModel.SwitchTabCommand.Execute(tabItem.Title);

		await Task.WhenAll(
			tab.ScaleTo(1, 150, Easing.SinInOut),
			viewContainerVerticalStackLayout.FadeTo(1, 150, Easing.SinInOut)
			);
    }
}