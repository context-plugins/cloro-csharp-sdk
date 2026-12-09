using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// The top of the card: the conditions now, or the day or hour the query asks for (e.g. "weather tomorrow")
/// </summary>
public record Current
{
    /// <summary>
    /// The time or day, as shown (e.g. "Wednesday 9:00 AM", "Now", "Thu")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("time")]
    public string? Time { get; init; }

    /// <summary>
    /// The sky, as shown (e.g. "Partly sunny")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public string? Condition { get; init; }

    /// <summary>
    /// Temperature, in <c>unit</c>. On <c>current</c> and each hour
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("temperature")]
    public double? Temperature { get; init; }

    /// <summary>
    /// Felt temperature, in <c>unit</c>. Present when the card shows it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feelsLike")]
    public double? FeelsLike { get; init; }

    /// <summary>
    /// High of the day, in <c>unit</c>. On each day, and on <c>current</c> when it shows a day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("high")]
    public double? High { get; init; }

    /// <summary>
    /// Low of the day, in <c>unit</c>. On each day, and on <c>current</c> when it shows a day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low")]
    public double? Low { get; init; }

    /// <summary>
    /// Chance of precipitation, as shown (e.g. "4%")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precipitation")]
    public string? Precipitation { get; init; }

    /// <summary>
    /// Humidity, as shown (e.g. "58%")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("humidity")]
    public string? Humidity { get; init; }

    /// <summary>
    /// Wind speed, as shown (e.g. "5 mph")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wind")]
    public string? Wind { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
