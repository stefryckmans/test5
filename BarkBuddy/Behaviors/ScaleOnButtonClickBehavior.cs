using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkBuddy.Behaviors
{
    public class ScaleOnButtonClickBehavior : Behavior<Button>
    {
        protected override void OnAttachedTo(Button button)
        {
            base.OnAttachedTo(button);

            button.Pressed += OnPressed;
            button.Released += OnReleased;
        }

        protected override void OnDetachingFrom(Button button)
        {
            base.OnDetachingFrom(button);

            button.Pressed -= OnPressed;
            button.Released -= OnReleased;
        }

        private async void OnPressed(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                await button.ScaleTo(0.90, 30, Easing.SinInOut);
            }
        }

        private async void OnReleased(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                await button.ScaleTo(1, 30, Easing.SinInOut);
            }
        }
    }
}
