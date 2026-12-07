namespace Api.Settings;

public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    public CorsSettings Cors { get; set; } = new();
}

public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = [];
}
