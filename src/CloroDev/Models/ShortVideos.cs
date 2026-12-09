using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Cards of Google's "Short videos" carousel (YouTube Shorts, TikTok, Instagram and Facebook reels), on desktop and mobile. Every card the page holds is returned. The field is omitted from <c>result</c> when the SERP has no Short videos carousel.
/// </summary>
public record ShortVideos
{
    /// <summary>
    /// Heading of the carousel as shown ("Short videos", "Vidéos courtes"), when it has one
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// <c>true</c> if the carousel is open on the page. <c>false</c> when it is in a closed section that the user opens with a tap.
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// The cards, in page order
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item2> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShortVideos? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Expanded.ValueEquals(other.Expanded)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Expanded);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
