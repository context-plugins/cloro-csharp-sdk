using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the MonitorMetaAi operation.
/// </summary>
public sealed record MonitorMetaAiRequest
{
    /// <summary>
    /// Request parameters for monitoring Meta AI responses
    /// </summary>
    public required MetaAiMonitorRequest Body { get; init; }
}
