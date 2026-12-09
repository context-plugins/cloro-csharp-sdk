using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation.Attributes;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record BatchTaskRequest
{
    [JsonPropertyName("taskType")]
    public required TaskType TaskType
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public WebhookBatchTaskRequest? Webhook { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskType.ValueEquals(other.TaskType)
            && Payload.ValueEquals(other.Payload)
            && Priority.ValueEquals(other.Priority)
            && IdempotencyKey.ValueEquals(other.IdempotencyKey)
            && Webhook.ValueEquals(other.Webhook)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
