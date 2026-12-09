using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record TaskStatusResponse
{
    [JsonPropertyName("task")]
    public required TaskModel Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("credits")]
    public required Credits Credits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public WebhookTaskStatusResponse? Webhook { get; init; }

    /// <summary>
    /// Present only when the task is <c>COMPLETED</c> or <c>FAILED</c>. For a <c>COMPLETED</c> task it is the provider's result; for a <c>FAILED</c> task it is the error, <c>{ "error": { "code", "message", "details" } }</c>, with <c>details</c> only when there is extra context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("response")]
    public IReadOnlyDictionary<string, JsonElement>? Response
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Task.ValueEquals(other.Task)
            && Credits.ValueEquals(other.Credits)
            && Webhook.ValueEquals(other.Webhook)
            && Response.ValueEquals(other.Response)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Task);
        hash.AddValue(Credits);
        hash.AddValue(Webhook);
        hash.AddValue(Response);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
