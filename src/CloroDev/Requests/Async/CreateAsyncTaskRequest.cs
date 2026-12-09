using CloroDev.Models;

namespace CloroDev.Requests.Async;

/// <summary>
/// The inputs of the CreateAsyncTask operation.
/// </summary>
public sealed record CreateAsyncTaskRequest
{
    public required BatchTaskRequest Body { get; init; }
}
