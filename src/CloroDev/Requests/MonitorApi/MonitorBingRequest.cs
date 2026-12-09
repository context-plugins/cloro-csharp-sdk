using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the MonitorBing operation.
/// </summary>
public sealed record MonitorBingRequest
{
    /// <summary>
    /// Request parameters for monitoring Bing search results
    /// </summary>
    public required BingMonitorRequest Body { get; init; }
}
