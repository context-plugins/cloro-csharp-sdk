using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Threads from Google's "Discussions and forums" block (Reddit, Quora, Facebook groups and other forums). The field is omitted from <c>result</c> when the SERP has no Discussions and forums block.
/// </summary>
public record DiscussionsAndForums
{
    /// <summary>
    /// The threads, in page order. Each thread has the answers Google shows when the thread is opened, for open and closed threads. Google opens only the first thread. The block's "See more" link is not followed. A post that Google also cites in the "What people are saying" block is in both <c>peopleAreSaying</c> and <c>discussionsAndForums</c>.
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item4> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiscussionsAndForums? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
