namespace TechApp.Infrastructure.Settings
{
    public class AppSettings
    {
        public const string SectionName = "Settings";
        public string DomainApiKey { get; init; } = null!;
        public string IFSBasicAuth { get; init; } = null!;
        public string IFSUri { get; init; } = null!;
        public string AppInsightConnectionString { get; init; } = null!;
        public bool IsImpersonated { get; init; }
    }
}
