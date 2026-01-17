using BarkBuddy.ViewModels;
using BarkBuddy.Models;

namespace BarkBuddy.Views.HomePage;

public partial class DiscoverView : ContentView
{
	public DiscoverView(DiscoverViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}