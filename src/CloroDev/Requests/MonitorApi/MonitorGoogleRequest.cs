using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the MonitorGoogle operation.
/// </summary>
public sealed record MonitorGoogleRequest
{
    /// <summary>
    /// Request parameters for monitoring Google search results
    /// </summary>
    public required V1MonitorGoogleRequest Body { get; init; }
}
