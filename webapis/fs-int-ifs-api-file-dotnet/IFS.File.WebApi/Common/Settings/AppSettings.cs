namespace IFS.File.WebApi.Common.Settings;

public class Settings
{
    public const string SectionName = "Settings";
    public string DomainApiKey { get; init; } = null!;
    public string IfsBasicAuth { get; init; } = null!;
    public string IfsUri { get; init; } = null!;
    public bool IsImpersonated { get; init; }
}
