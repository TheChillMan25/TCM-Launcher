using System.Windows.Controls;
using TCM_Launcher.ViewModel.UserControls.Sidebars;

namespace TCM_Launcher.View.UserControls.Sidebars
{
    public partial class LeftSidebarView : UserControl
    {
        private LeftSidebarViewModel viewModel => DataContext as LeftSidebarViewModel;

        public LeftSidebarView()
        {
            InitializeComponent();
        }

        private void HomeButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            viewModel.ShowHome();
        }

        private void SettingsButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            viewModel.ShowAppSettings();
        }

        private async void AddServerButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            await viewModel.OpenAddServerWindowAsync();
        }

        private void BugReportButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            viewModel.Bugreport();
        }
    }
}
