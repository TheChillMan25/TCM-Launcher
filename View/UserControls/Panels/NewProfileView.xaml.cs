using System.Windows;
using System.Windows.Controls;
using TCM_Launcher.Model.DB;
using TCM_Launcher.Model.DB.Versions;
using TCM_Launcher.ViewModel.UserControls.Panels;
using TCML_Class_library;

namespace TCM_Launcher.View.UserControls.Panels
{
    public partial class NewProfileView : UserControl
    {
        private NewProfileViewModel viewModel => DataContext as NewProfileViewModel;

        public NewProfileView()
        {
            InitializeComponent();
        }


        private async void VersionCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (VersionCombo.SelectedItem == null)
            {
                return;
            }
            
            if(viewModel.Vanilla != null) {
                string pName = ProfileNameInput.Text;
                await viewModel.UpdateLoaderVersionsAsync(viewModel.Vanilla.VersionName);
                ForgeVersionCombo.SelectedIndex = 0;
            }
        }

        private async void CreateProfileButton_Click(object sender, RoutedEventArgs e)
        {
            viewModel.CreateProfile();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            viewModel.Close();
        }

        private async void SelectVersion_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button button && button.Tag is string type)
            {
                if(Enum.TryParse<LoaderType>(type, out var enumType))
                    await viewModel.SelectLoaderTypeAsync(enumType);
            }
        }
    }
}
