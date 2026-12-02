
using System.Windows;

namespace IIS
{
    /// <summary>
    /// Stores the active state of an IIS navigation item.
    /// </summary>
    public static class NavigationState
    {
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.RegisterAttached(
                "IsActive",
                typeof(bool),
                typeof(NavigationState),
                new FrameworkPropertyMetadata(false));

        public static void SetIsActive(DependencyObject element, bool value)
        {
            element.SetValue(IsActiveProperty, value);
        }

        public static bool GetIsActive(DependencyObject element)
        {
            return (bool)element.GetValue(IsActiveProperty);
        }
    }
}
