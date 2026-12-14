using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

public record AsyncStatusResponse
{
    /// <summary>
    /// Number of tasks currently queued for this organization (status <c>QUEUED</c>).
    /// </summary>
    [JsonPropertyName("queuedTasks")]
    public required int QueuedTasks { get; init; }

    /// <summary>
    /// Number of tasks currently being processed for this organization (status <c>PROCESSING</c>).
    /// </summary>
    [JsonPropertyName("processingTasks")]
    public required int ProcessingTasks { get; init; }

    /// <summary>
    /// Queued task counts per priority level, ordered by priority descending. Only includes priority levels that have queued tasks.
    /// </summary>
    [JsonPropertyName("priorityBreakdown")]
    public required IReadOnlyList<PriorityBreakdown> PriorityBreakdown
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current concurrency usage. Null if unable to retrieve concurrency information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("concurrency")]
    public Concurrency? Concurrency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AsyncStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueuedTasks.ValueEquals(other.QueuedTasks)
            && ProcessingTasks.ValueEquals(other.ProcessingTasks)
            && PriorityBreakdown.ValueEquals(other.PriorityBreakdown)
            && Concurrency.ValueEquals(other.Concurrency)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueuedTasks);
        hash.AddValue(ProcessingTasks);
        hash.AddValue(PriorityBreakdown);
        hash.AddValue(Concurrency);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
