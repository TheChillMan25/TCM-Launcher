using System.Collections.ObjectModel;
using System.Windows;
using System.Xml.Linq;
using TCM_Launcher.Core.Utils;
using TCM_Launcher.Interfaces;
using TCM_Launcher.Model.DB;
using TCM_Launcher.Model.DB.Versions;
using TCM_Launcher.MVVM.ViewModel;
using TCML_Class_library;

namespace TCM_Launcher.ViewModel.UserControls.Panels
{
    public class NewProfileViewModel : ViewModelBase
    {
        public Action<GameProfile?>? OnPanelCloseRequested { get; set; }
        private readonly IVersionService versionService;
        public NewProfileViewModel(IVersionService versionService)
        {
            this.versionService = versionService;
        }

        private bool isModloader;
        public bool IsModloader
        {
            get { return isModloader; }
            set { isModloader = value; OnPropertyChange(); }
        }
        private LoaderType loaderType = LoaderType.VANILLA;
        /// <summary>
        /// Type of the selected loader.
        /// </summary>
        public LoaderType LoaderType
        {
            get { return loaderType; }
            set { loaderType = value; OnPropertyChange(); }
        }
        private string modLoaderVersionText;
        public string ModLoaderVersionText
        {
            get { return modLoaderVersionText; }
            set { modLoaderVersionText = value; OnPropertyChange(); }
        }

        private VanillaVersion vanilla;
        public VanillaVersion Vanilla
        {
            get { return vanilla; }
            set { vanilla = value; OnPropertyChange(); }
        }
        private string loader;
        /// <summary>
        /// Currently selected modloader version
        /// </summary>
        public string LoaderVersion
        {
            get { return loader; }
            set { loader = value; OnPropertyChange(); }
        }

        private List<VanillaVersion> versions;
        public List<VanillaVersion> Versions
        {
            get { return versions; }
            set 
            { 
                versions = value;
                OnPropertyChange();
            }
        }
        private List<string> loaderVersions;
        public List<string> LoaderVersions
        {
            get { return loaderVersions; }
            set 
            {
                loaderVersions = value;
                OnPropertyChange();
            }
        }
        public bool HasLoaderVersions => LoaderVersions.Count > 0;

        private bool canCreate = true;
        public bool CanCreate
        {
            get { return canCreate; }
            set {
                canCreate = value;
                OnPropertyChange();
            }
        }

        private string profileName;
        public string ProfileName
        {
            get { return profileName; }
            set
            {
                profileName = value;
                OnPropertyChange();
            }

        }

        public async Task InitializeVersions()
        {
            if (versionService.SyncTask != null)
            {
                await versionService.SyncTask;
            }
            Versions = await versionService.GetVanillaVersionsAsync();
            LoaderVersions = new();
        }

        public async Task UpdateLoaderVersionsAsync(string mcVersion)
        {
            try
            {
                switch (LoaderType)
                {
                    case LoaderType.FORGE:
                        var forge = await versionService.GetLoaderVersionsAsync<ForgeVersion>(mcVersion, "Forge");
                        LoaderVersions = forge.Select(v => v.VersionName).ToList();
                        LoaderVersion = LoaderVersions[0];
                        OnPropertyChange(nameof(HasLoaderVersions));
                        break;
                    case LoaderType.FABRIC:
                        var fabric = await versionService.GetLoaderVersionsAsync<FabricVersion>(mcVersion, "Fabric");
                        LoaderVersions = fabric.Select(f =>  f.VersionName).ToList();
                        LoaderVersion = LoaderVersions[0];
                        OnPropertyChange(nameof(HasLoaderVersions));
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                LoaderVersions.Clear();
                OnPropertyChange(nameof(HasLoaderVersions));
                Logger.Error($"There was an exception during updating forge versions for minecraft {mcVersion}", ex);
                MessageBox.Show($"An error occured during fetching forge versions.", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void Close()
        {
            OnPanelCloseRequested?.Invoke(null);
        }

        public void CreateProfile()
        {
            string loaderTypeText = LoaderType == LoaderType.VANILLA ? "Vanilla" : LoaderType == LoaderType.FORGE ? "Forge" : "Fabric";
            string loaderVersionText = LoaderType != LoaderType.VANILLA ? $"-{LoaderVersion}" : string.Empty;
            var p = new GameProfile
            {
                ProfileName = string.IsNullOrEmpty(ProfileName) ? $"{loaderTypeText} {Vanilla.VersionName}{loaderVersionText}" : ProfileName,
                MCVersion = vanilla.VersionName,
                LoaderType = LoaderType,
                LoaderVersion = LoaderType != LoaderType.VANILLA ? LoaderVersion : null,
            };
            OnPanelCloseRequested?.Invoke(p);
        }

        public async Task SelectLoaderTypeAsync(LoaderType type)
        {
            if (LoaderType == type) return;
            switch (type)
            {
                case LoaderType.VANILLA:
                    IsModloader = false;
                    break;
                case LoaderType.FORGE:
                    ModLoaderVersionText = "Forge version";
                    IsModloader = true;
                    break;
                case LoaderType.FABRIC:
                    ModLoaderVersionText = "Fabric version";
                    IsModloader = true;
                    break;
            }
            LoaderType = type;
            if(Vanilla != null) await UpdateLoaderVersionsAsync(Vanilla.VersionName);
        }
    }
}
