using TCM_Launcher.Interfaces;
using TCM_Launcher.Model.DB;
using TCM_Launcher.MVVM.ViewModel;

namespace TCM_Launcher.ViewModel.UserControls.Panels
{
	public class ProfileSettingsViewModel : ViewModelBase
    {
		private readonly IGameProfileService gameProfileService;
		private readonly IProfileSettingsService profileSettingsService;
		private readonly IProfileModService profileModService;
        public ProfileSettingsViewModel(IGameProfileService gameProfileService, IProfileSettingsService profileSettingsService, IProfileModService profileModService)
        {
			this.gameProfileService = gameProfileService;
			this.profileSettingsService = profileSettingsService;
			this.profileModService = profileModService;
        }

        public Action? OnPanelCloseRequested { get; set; }

        private GameProfile gameProfile;

		public GameProfile GameProfile
		{
			get { return gameProfile; }
			set 
			{ 
				gameProfile = value;
				OnPropertyChange();
			}
		}
		
		private ProfileSettings settings;

		public ProfileSettings Settings
		{
			get { return settings; }
			set 
			{ 
				settings = value;
				OnPropertyChange();
			}
		}

		private int maxRam;

		public int MaxRam
        {
			get { return maxRam; }
			set 
			{
				maxRam = value;
				OnPropertyChange();
			}
		}

		private string jvmArgs;

		public string JVMArgs
		{
			get { return jvmArgs; }
			set 
			{
				jvmArgs = value;
				OnPropertyChange();
			}
		}

		private string title;

		public string Title
		{
			get { return title; }
			set 
			{
				title = value;
				OnPropertyChange();
			}
		}

		public async Task Initialize(GameProfile p)
		{

            GameProfile = p;
            Title = $"{GameProfile.ProfileName} : Settings";
            Settings = await profileSettingsService.GetProfileSettings(GameProfile.Id);
            MaxRam = Settings.Ram ?? 4096;
            JVMArgs = Settings.JVMArgs ?? "";
        }

		public async Task SaveSettingsAsync(string pName, int ram, string jvmArgs)
		{
			
			if(GameProfile.ProfileName != pName)
			{
				GameProfile.ProfileName = pName;
				await gameProfileService.UpdateProfileAsync(GameProfile);
			}
			var settings = new ProfileSettings
			{
				GameProfileId = GameProfile.Id,
				Ram = ram,
				JVMArgs = jvmArgs
			};
            await profileSettingsService.SetProfileSettingsAsync(settings);
            var manifest = await profileModService.LoadManifestAsync(GameProfile.Id);
            if (manifest != null && pName != manifest.ProfileName)
            {
                manifest.ProfileName = pName;
				manifest.Settings = settings;
                await profileModService.SaveManifestAsync(GameProfile.Id, manifest);
            }
			Close();
        }

        public void Close()
        {
			OnPanelCloseRequested?.Invoke();
        }
    }
}
