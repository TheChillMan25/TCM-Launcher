using System.IO;
using System.Windows;
using TCML_Class_library;

namespace TCM_Launcher.Core.Utils
{
    public static class Constants
    {
#if DEBUG
        private static readonly string launcherFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TCM Launcher Debug");
#else
        private static readonly string launcherFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TCM Launcher");
#endif
        public static readonly string LauncherFolder = PathUtils.GetSafePath(launcherFolder);
        public static readonly string SharedPath = Path.Combine(LauncherFolder, "shared");
        public static readonly string ProfilesPath = Path.Combine(LauncherFolder, "profiles");
        public static readonly int DefaultRam = 4096;
        public static readonly string BugReportFormURL = "https://forms.gle/UxmTjoazkzG5yLBd6";
        public static readonly string AccountsJSONPath = Path.Combine(LauncherFolder, "accounts.json");
        public static readonly string ProfileManifest = "profile_manifest.json";

        public enum LauncherWindowBehaviour
        {
            Minimize, Close, KeepOpen
        }
        public enum ContentToShow
        {
            Home, Settings
        }

        public static void MessageBoxError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static bool IsWindowOpen<T>(string name = "") where T : Window
        {
            return string.IsNullOrEmpty(name) ? 
                App.Current.Windows.OfType<T>().Any(w => w.IsVisible) :
                App.Current.Windows.OfType<T>().Any(w => w.IsVisible && w.Name.Equals(name));
        }

        public static string GetLoaderName(LoaderType loaderType)
        {
            switch (loaderType)
            {
                case LoaderType.FORGE:
                    return "Forge";
                case LoaderType.FABRIC:
                    return "Fabric";
                default:
                    return "Vanilla";
            }
        }
    }
}
