using CmlLib.Core;
using CmlLib.Core.Installer.Forge;
using CmlLib.Core.ModLoaders.FabricMC;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http;
using System.Windows;
using TCM_Launcher.Core.DBContext;
using TCM_Launcher.Core.Utils;
using TCM_Launcher.Interfaces;
using TCM_Launcher.Model.DB;
using TCM_Launcher.Model.DB.Versions;

namespace TCM_Launcher.Services
{
    public class VersionsService : IVersionService
    {
        private readonly IAppSettingsService appSettingsService;
        public VersionsService(IAppSettingsService appSettingsService)
        {
            this.appSettingsService = appSettingsService;
        }

        public Task SyncTask { get; private set; }

        public void StartVersionCheck()
        {
            if (SyncTask == null || SyncTask.IsCompleted)
            {
                SyncTask = CheckVersionsAsync();
            }
        }

        public async Task<List<VanillaVersion>> GetVanillaVersionsAsync()
        {
            try
            {
                using var db = new LauncherDBContext();
                return await db.VanillaVersions.OrderByDescending(v => v.VersionName).ToListAsync();
            }
            catch(Exception ex)
            {
                Logger.Error("There was an exception during reading vanilla versions", ex);
                return new List<VanillaVersion>();
            }
        }

        public async Task<List<T>> GetLoaderVersionsAsync<T>(string mcVersion, string loaderType) where T : LoaderVersionBase
        {
            try
            {
                using var db = new LauncherDBContext();
                var dbSet = db.Set<T>();

                var versions = dbSet.AsNoTracking().AsEnumerable().Where(v => string.Equals(v.MCVersion, mcVersion)).OrderByDescending(v =>
                {
                    if(Version.TryParse(v.VersionName, out Version parsed))
                    {
                        return parsed;
                    }
                    return new Version(0, 0, 0);
                }).ToList();
                return versions;
            }
            catch (Exception ex)
            {
                Logger.Error($"There was an exception when getting {loaderType} versions", ex);
                return new List<T>();
            }
        }

        private async Task CheckVersionsAsync()
        {
            bool isInternet = await NetworkUtil.IsInternetAvailableAsync();
            if (!isInternet)
            {
                Logger.Error("No internet. Couldn't check versions.");
                return;
            }
            var checkNeeded = await IsCheckNeededAsync();
            if (!checkNeeded) return;
            string sharedPath = Constants.SharedPath;
            MinecraftPath dummyPath = new MinecraftPath(sharedPath);
            var dummyLauncher = new MinecraftLauncher(dummyPath);
            var dummyForgeInstaller = new ForgeInstaller(dummyLauncher);
            var dummyFabricInstaller = new FabricInstaller(new HttpClient());

            try
            {
                var vVersions = await dummyLauncher.GetAllVersionsAsync();

                var nV = (string v, uint sV) => {
                    var vSplit = v.Split(".");
                    if (vSplit.Length >= 2 && uint.TryParse(vSplit[0], out var mainV) && uint.TryParse(vSplit[1], out var secV))
                    {
                        return mainV > 1 || (mainV == 1 && secV >= sV);
                    }
                    return false;
                };

                var releaseVersions = vVersions.Where(v => v.Type == "release").Where(v => nV(v.Name, 14)).ToList();

                List<VanillaVersion> vanillaEntities = releaseVersions.Select(v => new VanillaVersion
                {
                    VersionName = v.Name,
                    Type = v.Type,
                }).ToList();

                var forgeEntitiesBag = new ConcurrentBag<ForgeVersion>();
                var fabricEntitiesBag = new ConcurrentBag<FabricVersion>();
                var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = appSettingsService.AppSettings.MaximumParalellDownloads };

                var forgeVerTask = Parallel.ForEachAsync(releaseVersions, parallelOptions, async (v, token) =>
                {
                    try
                    {
                        var fVersions = await dummyForgeInstaller.GetForgeVersions(v.Name);

                        if (fVersions != null)
                        {
                            foreach (var fV in fVersions)
                            {
                                forgeEntitiesBag.Add(new ForgeVersion
                                {
                                    VersionName = fV.ForgeVersionName,
                                    MCVersion = v.Name,
                                    Recommended = fV.IsRecommendedVersion
                                });
                            }
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        Logger.Error($"There was an exception during paralell reading forge version {v.Name}", ex);
                    }
                });
                var fabricVerTask = Parallel.ForEachAsync(releaseVersions, parallelOptions, async (v, token) =>
                {
                    try
                    {
                        var fVersions = await dummyFabricInstaller.GetLoaders(v.Name);

                        if (fVersions != null)
                        {
                            foreach (var fV in fVersions)
                            {
                                Console.WriteLine($"{fV.Version}");
                                fabricEntitiesBag.Add(new FabricVersion
                                {
                                    VersionName = fV.Version,
                                    MCVersion = v.Name,
                                    Recommended = fV.Stable
                                });
                            }
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        Logger.Error($"There was an exception during paralell reading fabric version {v.Name}", ex);
                    }
                });
                await Task.WhenAll(forgeVerTask, fabricVerTask);

                using var db = new LauncherDBContext();
                await CheckNewVersionsAsync(db, vanillaEntities, f => f.VersionName, "Vanilla");
                await CheckNewVersionsAsync(db, forgeEntitiesBag.ToList(), f => f.VersionName, "Forge");
                await CheckNewVersionsAsync(db, fabricEntitiesBag.ToList(), f => f.VersionName, "Fabric");
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.Error($"There was an exception during checking versions", ex);
                MessageBox.Show($"An error occured during fetching versions.", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task CheckNewVersionsAsync<T>(
            LauncherDBContext db, 
            List<T> freshData,
            Func<T, string> keySelector, 
            string entityLabel) where T : class
        {
            try
            {
                var dbSet = db.Set<T>();
                var existingKeys = dbSet.AsNoTracking().AsEnumerable().Select(keySelector).ToHashSet();
                var newEntities = freshData.Where(item => !existingKeys.Contains(keySelector(item))).ToList();

                if (newEntities.Any())
                {
                    await db.AddRangeAsync(newEntities);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"There was an exception during saving {entityLabel} versions to database", ex);
                Constants.MessageBoxError($"Error during saving {entityLabel} versions to database.");
            }
        }
        private async Task<bool> IsCheckNeededAsync()
        {
            try
            {
                using var db = new LauncherDBContext();
                var date = DateTime.Now;
                var lastCheck = await db.AppMetaData.FirstOrDefaultAsync(d => d.Key == "Version_Check_Date");
                if(lastCheck == null)
                {
                    lastCheck = new AppMetaData
                    {
                        Key = "Version_Check_Date",
                        Value = date.ToString("o", CultureInfo.InvariantCulture),
                        UpdatedAt = date
                    };
                    await db.AppMetaData.AddAsync(lastCheck);
                    await db.SaveChangesAsync();
                    return true;
                }

                var checkNeeded = lastCheck.UpdatedAt.Date != DateTime.Now.Date;    
                if (checkNeeded)
                {
                    lastCheck.Value = date.ToString();
                    lastCheck.UpdatedAt = date;
                    db.AppMetaData.Update(lastCheck);
                    await db.SaveChangesAsync();
                }
                return checkNeeded;
            }
            catch (Exception ex)
            {
                Logger.Error("There was an exception when checking version check neccessity.", ex);
                return true;
            }
        }
    }
}
