using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BarkBuddy.Models;
using BarkBuddy.Views.HomePage;
using System.Collections.ObjectModel;
using MauiIcons.FontAwesome.Solid;

namespace BarkBuddy.ViewModels
{
    public partial class HomePageViewModel : ObservableObject
    {
        [ObservableProperty]
        private TabItem activeTab;

        Color _activeColorBackground = (Color)Application.Current.Resources["Primary_Soft"];
        Color _activeColor = (Color)Application.Current.Resources["Primary_Prominent"];
        Color _inactiveColor = Colors.Gray;

        public ObservableCollection<TabItem> Tabs { get; set; }
   
        public HomePageViewModel()
        {
            Tabs = new ObservableCollection<TabItem>
            {
                new TabItem {Title = "Settings", TabIcon = FontAwesomeSolidIcons.Gear, ViewType = typeof(SettingsView), TabColor = _inactiveColor},
                new TabItem {Title = "Matches", TabIcon = FontAwesomeSolidIcons.Heart, ViewType = typeof(MatchesView), TabColor = _inactiveColor},
                new TabItem {Title = "Discover", TabIcon = FontAwesomeSolidIcons.Compass, ViewType = typeof(DiscoverView), TabColor = _activeColor},
                new TabItem {Title = "Buddy", TabIcon = FontAwesomeSolidIcons.Dog, ViewType = typeof(BuddyView), TabColor = _inactiveColor},
                new TabItem {Title = "Profile", TabIcon = FontAwesomeSolidIcons.User, ViewType = typeof(ProfileView), TabColor = _inactiveColor}
            };

            ActiveTab = Tabs.FirstOrDefault(x => x.Title == "Discover");
        }

        [RelayCommand]
        private void SwitchTab(string title)
        {
            foreach (var tab in Tabs)
            {
                tab.TabColor = tab.Title == title ? _activeColor : _inactiveColor;
            }
            ActiveTab = Tabs.FirstOrDefault(x => x.Title == title);
        } 
    }
}
