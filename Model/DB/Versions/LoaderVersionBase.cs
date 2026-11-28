namespace TCM_Launcher.Model.DB.Versions
{
    public class LoaderVersionBase : VersionBase
    {
        public string MCVersion { get; set; }
        public bool Recommended { get; set; }
    }
}
