using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Answer
{
    /// <summary>
    /// The text of the answer, or the excerpt of the thread, as shown
    /// </summary>
    [JsonPropertyName("snippet")]
    public required string Snippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>true</c> when Google labels the answer "Top answer". Omitted otherwise
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topAnswer")]
    public bool? TopAnswer { get; init; }

    /// <summary>
    /// The line under the answer, as shown. Omitted when there is none
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Answer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Snippet.ValueEquals(other.Snippet)
            && TopAnswer.ValueEquals(other.TopAnswer)
            && Extensions.ValueEquals(other.Extensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Snippet);
        hash.AddValue(TopAnswer);
        hash.AddValue(Extensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
