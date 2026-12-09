using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Posts of Google's "Latest posts from …" block: the recent posts of the social accounts of a person, a team or an organization. Every post the page holds is returned. The field is omitted from <c>result</c> when the SERP has no Latest posts block.
/// </summary>
public record LatestPosts
{
    /// <summary>
    /// Heading of the block as shown ("Latest posts from Barack Obama"), when it has one
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// <c>true</c> if the block is open on the page. <c>false</c> when it is in a closed section that the user opens with a tap.
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// The posts, in page order
    /// </summary>
    [JsonPropertyName("posts")]
    public required IReadOnlyList<Post> Posts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LatestPosts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Expanded.ValueEquals(other.Expanded)
            && Posts.ValueEquals(other.Posts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Expanded);
        hash.AddValue(Posts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
