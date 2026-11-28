using TCM_Launcher.Model.DB.Versions;

namespace TCM_Launcher.Interfaces
{
    public interface IVersionService
    {
        Task SyncTask { get; }
        void StartVersionCheck();
        Task<List<VanillaVersion>> GetVanillaVersionsAsync();
        Task<List<T>> GetLoaderVersionsAsync<T>(string mcVersion, string loaderType) where T : LoaderVersionBase;
    }
}
