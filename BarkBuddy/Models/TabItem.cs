using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MauiIcons.FontAwesome.Solid;

namespace BarkBuddy.Models
{
    public partial class TabItem : ObservableObject
    {
        public string Title { get; set; }
        public FontAwesomeSolidIcons TabIcon { get; set; }
        public Type ViewType { get; set; }

        [ObservableProperty]
        private Color tabColor;
    }
}
