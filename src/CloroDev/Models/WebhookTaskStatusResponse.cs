using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

public record WebhookTaskStatusResponse
{
    /// <summary>
    /// The <c>webhook.url</c> you set when creating the task.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When your endpoint acknowledged the webhook with a <c>2xx</c>. Null until then.
    /// </summary>
    [JsonPropertyName("deliveredAt")]
    public required DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>
    /// Whether your endpoint has acknowledged the webhook with a <c>2xx</c>.
    /// </summary>
    [JsonPropertyName("delivered")]
    public required bool Delivered { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
