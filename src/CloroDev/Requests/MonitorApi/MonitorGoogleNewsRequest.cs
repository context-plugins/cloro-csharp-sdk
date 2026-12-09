using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the MonitorGoogleNews operation.
/// </summary>
public sealed record MonitorGoogleNewsRequest
{
    /// <summary>
    /// Request parameters for monitoring Google News results
    /// </summary>
    public required V1MonitorGoogleNewsRequest Body { get; init; }
}
