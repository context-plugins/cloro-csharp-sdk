using CloroDev.Models;

namespace CloroDev.Requests.MonitorApi;

/// <summary>
/// The inputs of the ResolveGoogleGoto operation.
/// </summary>
public sealed record ResolveGoogleGotoRequest
{
    /// <summary>
    /// The Google redirect link to resolve
    /// </summary>
    public required V1MonitorGoogleGotoRequest Body { get; init; }
}
