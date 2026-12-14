using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Validation.Attributes;
using Cloro.Models.Enums;

namespace Cloro.Models;

public record BatchTaskRequest2
{
    /// <summary>
    /// The AI provider to use for this task.
    /// </summary>
    [JsonPropertyName("taskType")]
    public required TaskTypeBatchTaskRequest2 TaskType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider's request body, validated against the same schema as its sync endpoint (for example <c>ChatGPTMonitorRequest</c>). That makes <c>country</c> required here too, or <c>gl</c> on the Google endpoints. For <c>GOOGLE_PRODUCT</c>, send only <c>productResultToken</c>.
    /// </summary>
    [JsonPropertyName("payload")]
    public required IReadOnlyDictionary<string, JsonElement> Payload
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Task priority level (1-10). Higher numbers are processed first. Defaults to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    [Minimum(1)]
    [Maximum(10)]
    public int? Priority { get; init; } = 1;

    /// <summary>
    /// Unique string to prevent duplicate task creation. Must be unique across your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idempotencyKey")]
    public string? IdempotencyKey { get; init; }

    /// <summary>
    /// Webhook configuration for task completion notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public Webhook? Webhook { get; init; }

    public virtual bool Equals(BatchTaskRequest2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskType.ValueEquals(other.TaskType)
            && Payload.ValueEquals(other.Payload)
            && Priority.ValueEquals(other.Priority)
            && IdempotencyKey.ValueEquals(other.IdempotencyKey)
            && Webhook.ValueEquals(other.Webhook);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskType);
        hash.AddValue(Payload);
        hash.AddValue(Priority);
        hash.AddValue(IdempotencyKey);
        hash.AddValue(Webhook);

        return hash.ToHashCode();
    }
}
