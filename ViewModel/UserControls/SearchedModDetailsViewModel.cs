using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Forms;
using TCM_Launcher.Interfaces;
using TCM_Launcher.Model.Mods;
using TCM_Launcher.MVVM.ViewModel;
using TCM_Launcher.ViewModel.UserControls.ControlItems;
using TCML_Class_library;

namespace TCM_Launcher.ViewModel.UserControls
{
    public class SearchedModDetailsViewModel : ViewModelBase
    {

		private IDownloadService downloadService;
        private IProfileModService profileModService;
        public SearchedModDetailsViewModel(IDownloadService downloadService, IProfileModService profileModService)
        {
            this.downloadService = downloadService;
			this.profileModService = profileModService;
        }

		public Func<string?, string?, string?, LoaderType?, Task>? OnBackToBrowseRequested;
		public Action<List<ProfileModInfo>>? OnModpackUpdated;

        public string ProfileId { get; set; }
        public string MCVersion { get; set; }
        public LoaderType ProfileLoaderType { get; set; }

        private ModDetails details;
		public ModDetails Details
		{
			get { return details; }
			set 
			{ 
				details = value;
				OnPropertyChange();
			}
		}

		public List<ModVersionCardViewModel> ModrinthVersions { get; set; }
		private bool modrinthVersionsVisible;

		public bool ModrinthVersionsVisible
        {
			get { return modrinthVersionsVisible; }
			set { 
				if (modrinthVersionsVisible != value) 
				{
					modrinthVersionsVisible = value; 
					OnPropertyChange(); 
				}
			} 
		}

		public List<ModVersionCardViewModel> CurseforgeVersions { get; set; }

        private bool installEnabled = true;
		public bool IsLatestBindedToProfile
        {
			get { return installEnabled; }
			set 
			{
				installEnabled = value; 
				OnPropertyChange(); 
				OnPropertyChange(nameof(CanInstallLatest)); 
			}
		}

		private bool isInstalling = false;
		public bool IsInstalling
        {
			get { return isInstalling; }
			set 
			{
				isInstalling = value;
				OnPropertyChange();
                OnPropertyChange(nameof(CanInstallLatest));
            }
		}

		public bool CanInstallLatest => !IsLatestBindedToProfile && !IsInstalling;

        private string installText;
		public string InstallText
		{
			get { return installText; }
			set { installText = value; OnPropertyChange(); }
		}

		public async Task SetVersionsAsync()
		{
            if (Details?.ModrinthVersions == null) return;

            ModrinthVersions = Details.ModrinthVersions.Select(v =>
			{
				var mVVM = App.ServiceProvider.GetRequiredService<ModVersionCardViewModel>();
				mVVM.Version = v;
				mVVM.ProfileId = ProfileId;
				mVVM.OnAddToProfileRequested = AddModToProfileAsync;
				return mVVM;
			}).ToList();
			CurseforgeVersions = Details.CurseforgeVersions.Select(v =>
            {
                var mVVM = App.ServiceProvider.GetRequiredService<ModVersionCardViewModel>();
                mVVM.Version = v;
                mVVM.ProfileId = ProfileId;
                mVVM.OnAddToProfileRequested = AddModToProfileAsync;
                return mVVM;
            }).ToList();
            await SetLatestBindedEnabled();
            await RefreshVersionCardsStatusAsync();
		}

        private async Task RefreshVersionCardsStatusAsync()
        {
			var tasks = new List<Task>();
            if (!(ModrinthVersions == null || !ModrinthVersions.Any())) tasks.AddRange(ModrinthVersions.Select(v => v.SetIsBindedToProfile()));
            if (!(CurseforgeVersions== null || !CurseforgeVersions.Any())) tasks.AddRange(CurseforgeVersions.Select(v => v.SetIsBindedToProfile()));
			await Task.WhenAll(tasks);
        }

        public async Task AddLatestAsync()
		{
			var latest = ModrinthVersions.FirstOrDefault()?.Version;
			if (latest != null)
			{
				try
				{
					IsInstalling = true;
                    await AddModToProfileAsync(latest);
                }
				finally
				{
					IsInstalling = false;
				}
			}
			else MessageBox.Show("There was an error fetching file data.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
			await SetLatestBindedEnabled(latest);
		}

		public async Task AddModToProfileAsync(ModVersion version)
        {
			var mods = await profileModService.AddModWithDependenciesAsync(ProfileId, MCVersion, Details, version, ProfileLoaderType);
			OnModpackUpdated?.Invoke(mods);
			await RefreshVersionCardsStatusAsync();
			await SetLatestBindedEnabled();
        }

        private async Task SetLatestBindedEnabled(ModVersion? latest = null)
        {
			bool isLatestModrinthBinded = false;
			if(latest == null && ModrinthVersions.Any()) 
			{ 
				latest = ModrinthVersions.FirstOrDefault()?.Version; 
				isLatestModrinthBinded = await profileModService.IsVersionBindedToProfileAsync(ProfileId, latest);
			}
			if (!isLatestModrinthBinded)
			{
				latest = CurseforgeVersions.FirstOrDefault()?.Version;
				var isLatestCurseforgeBinded = await profileModService.IsVersionBindedToProfileAsync(ProfileId, latest);
				IsLatestBindedToProfile = isLatestCurseforgeBinded;
				if (isLatestCurseforgeBinded && ModrinthVersions.Count == 0) ModrinthVersionsVisible = false;
				else ModrinthVersionsVisible = true;
            }
			else
			{
                IsLatestBindedToProfile = isLatestModrinthBinded;
            }
			InstallText = IsLatestBindedToProfile ? "Installed" : "Install";
        }

        public void BackToBrowse()
        {
			OnBackToBrowseRequested?.Invoke(null, null, null, ProfileLoaderType);
        }
    }
}
