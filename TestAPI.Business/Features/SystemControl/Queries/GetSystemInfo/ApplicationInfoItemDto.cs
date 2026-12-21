namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class ApplicationInfoItemDto
{
    // The name of the application as defined in the host configuration.
    public string Name { get; set; } = string.Empty;

    // The current semantic version of the running assembly.
    public string Version { get; set; } = string.Empty;

    // The deployment environment — Development, Staging or Production.
    public string Environment { get; set; } = string.Empty;
}