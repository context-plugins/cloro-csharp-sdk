using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;
using Cloro.Models.OneOf;

namespace Cloro.Models;

public record BatchTaskResponse
{
    /// <summary>
    /// Always true for a successfully processed batch (individual tasks may still fail).
    /// </summary>
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// Aggregate counts for the batch.
    /// </summary>
    [JsonPropertyName("summary")]
    public required Summary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-task results preserving the original input order by index.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<ResultCloroDevAsyncApi> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Summary.ValueEquals(other.Summary)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Summary);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
