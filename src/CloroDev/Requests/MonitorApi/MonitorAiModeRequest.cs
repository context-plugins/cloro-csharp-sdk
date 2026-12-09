using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the MonitorAiMode operation.
/// </summary>
public sealed record MonitorAiModeRequest
{
    /// <summary>
    /// Request parameters for monitoring AI Mode responses
    /// </summary>
    public required V1MonitorAimodeRequest Body { get; init; }
}
