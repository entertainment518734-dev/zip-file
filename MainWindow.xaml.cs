
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using IIS.UI.Views;

namespace IIS
{
    /// <summary>
    /// Main IIS application window.
    /// Global application shell and page navigation.
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isSidebarCollapsed;

        public MainWindow()
        {
            InitializeComponent();

            // Screen-adjusted startup size.
            double workAreaWidth = SystemParameters.WorkArea.Width;
            double workAreaHeight = SystemParameters.WorkArea.Height;

            Width = Math.Min(1200, workAreaWidth * 0.90);
            Height = Math.Min(760, workAreaHeight * 0.88);

            MinWidth = Math.Min(900, workAreaWidth);
            MinHeight = Math.Min(600, workAreaHeight);

            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowState = WindowState.Normal;

            // Load the IIS Home Screen.
            LoadHomeView();

            // Apply the initial expanded sidebar layout.
            UpdateNavigationLabels();
        }

        // HOME SCREEN
        private void LoadHomeView()
        {
            SetActiveNavigation("Home");

            pnlPageContent.Children.Clear();

            HomeView homeView = new HomeView();
            pnlPageContent.Children.Add(homeView);

            lblCurrentPage.Text = "Home";
            lblPageTitle.Text = "Welcome to IIS";
        }

        // PLACEHOLDER PAGE
        private void LoadPlaceholderPage(string pageName)
        {
            pnlPageContent.Children.Clear();

            Border placeholderCard = new Border
            {
                Style = (Style)FindResource("IIS.Card"),
                Padding = new Thickness(24),
                VerticalAlignment = VerticalAlignment.Top
            };

            StackPanel content = new StackPanel();

            TextBlock title = new TextBlock
            {
                Text = pageName,
                Style = (Style)FindResource("IIS.Text.SectionTitle")
            };

            TextBlock description = new TextBlock
            {
                Text = "This section is part of the IIS application architecture. Its features will be implemented in the relevant development phase.",
                Style = (Style)FindResource("IIS.Text.Secondary"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 12, 0, 0)
            };

            content.Children.Add(title);
            content.Children.Add(description);

            placeholderCard.Child = content;
            pnlPageContent.Children.Add(placeholderCard);

            lblCurrentPage.Text = pageName;
            lblPageTitle.Text = pageName;
        }

        // ACTIVE NAVIGATION STATE
        private void SetActiveNavigation(string activePage)
        {
            string[] navigationNames =
            {
                "navHome",
                "navIntelligence",
                "navWorkspaces",
                "navAgents",
                "navMemory",
                "navModels",
                "navTools",
                "navDevices",
                "navOrganization",
                "navSecurity",
                "navSettings"
            };

            foreach (string navigationName in navigationNames)
            {
                if (FindName(navigationName) is Button button)
                {
                    bool isActive = string.Equals(
                        button.Tag as string,
                        activePage,
                        StringComparison.OrdinalIgnoreCase);

                    NavigationState.SetIsActive(button, isActive);
                }
            }
        }

        // WINDOW TITLE BAR
        private void TitleBar_MouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (FindParentButton(e.OriginalSource as DependencyObject) != null)
                return;

            if (e.ChangedButton != MouseButton.Left)
                return;

            if (e.ClickCount == 2)
            {
                ToggleMaximize();
                return;
            }

            if (WindowState == WindowState.Maximized)
                return;

            DragMove();
        }

        private Button? FindParentButton(DependencyObject? source)
        {
            while (source != null)
            {
                if (source is Button button)
                    return button;

                source = VisualTreeHelper.GetParent(source);
            }

            return null;
        }

        private void btnWindowMinimize_Click(
            object sender,
            RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnWindowMaximize_Click(
            object sender,
            RoutedEventArgs e)
        {
            ToggleMaximize();
        }

        private void ToggleMaximize()
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                btnWindowMaximize.Content = "□";
                btnWindowMaximize.ToolTip = "Maximize";
            }
            else
            {
                WindowState = WindowState.Maximized;
                btnWindowMaximize.Content = "❐";
                btnWindowMaximize.ToolTip = "Restore";
            }
        }

        private void btnWindowClose_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }

        // SIDEBAR TOGGLE
        private void btnSidebarToggle_Click(
            object sender,
            RoutedEventArgs e)
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;

            SidebarColumn.Width = new GridLength(
                _isSidebarCollapsed ? 76 : 250);

            UpdateNavigationLabels();
        }

        // SIDEBAR COLLAPSE / EXPAND LAYOUT
        private void UpdateNavigationLabels()
        {
            var navigationItems =
                new (string Name, string Full, string Compact)[]
                {
                    ("navHome", "⌂     Home", "⌂"),
                    ("navIntelligence", "✧     Intelligence", "✧"),
                    ("navWorkspaces", "▦     Workspaces", "▦"),
                    ("navAgents", "◈     Agents", "◈"),
                    ("navMemory", "▤     Memory", "▤"),
                    ("navModels", "◉     Models", "◉"),
                    ("navTools", "⚒     Tools", "⚒"),
                    ("navDevices", "▣     Devices", "▣"),
                    ("navOrganization", "♙     Organization", "♙"),
                    ("navSecurity", "⬡     Security", "⬡"),
                    ("navSettings", "⚙     Settings", "⚙")
                };

            // Update navigation buttons.
            foreach (var item in navigationItems)
            {
                if (FindName(item.Name) is Button button)
                {
                    button.Content = _isSidebarCollapsed
                        ? item.Compact
                        : item.Full;

                    button.Padding = _isSidebarCollapsed
                        ? new Thickness(0)
                        : new Thickness(14, 0, 14, 0);

                    button.HorizontalContentAlignment =
                        _isSidebarCollapsed
                            ? HorizontalAlignment.Center
                            : HorizontalAlignment.Left;

                    button.HorizontalAlignment =
                        HorizontalAlignment.Stretch;

                    button.ToolTip = _isSidebarCollapsed
                        ? item.Full.Trim()
                        : null;
                }
            }

            // Hide or show group headings.
            Visibility groupVisibility = _isSidebarCollapsed
                ? Visibility.Collapsed
                : Visibility.Visible;

            lblMainGroup.Visibility = groupVisibility;
            lblSystemGroup.Visibility = groupVisibility;

            // Adjust separator spacing.
            Thickness separatorMargin = _isSidebarCollapsed
                ? new Thickness(8, 10, 8, 10)
                : new Thickness(8, 14, 8, 14);

            sepMainSystem.Margin = separatorMargin;
            sepSystemSettings.Margin = separatorMargin;

            // Update sidebar footer.
            if (_isSidebarCollapsed)
            {
                lblSidebarSlogan.Visibility = Visibility.Collapsed;

                lblSidebarBrand.HorizontalAlignment =
                    HorizontalAlignment.Center;

                pnlSidebarFooterContent.HorizontalAlignment =
                    HorizontalAlignment.Center;

                pnlSidebarFooter.Padding =
                    new Thickness(0, 14, 0, 14);
            }
            else
            {
                lblSidebarSlogan.Visibility = Visibility.Visible;

                lblSidebarBrand.HorizontalAlignment =
                    HorizontalAlignment.Left;

                pnlSidebarFooterContent.HorizontalAlignment =
                    HorizontalAlignment.Stretch;

                pnlSidebarFooter.Padding =
                    new Thickness(14);
            }
        }

        // NAVIGATION
        private void NavigationButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.Tag is not string pageName)
            {
                return;
            }

            SetActiveNavigation(pageName);

            if (pageName == "Home")
            {
                LoadHomeView();
                return;
            }

            LoadPlaceholderPage(pageName);
        }

        // PLACEHOLDER ACTIONS
        private void PlaceholderButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "This feature will be implemented in a later IIS development step.",
                "IIS",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
