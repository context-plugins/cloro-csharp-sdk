using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;
using Cloro.Models.Enums;

namespace Cloro.Models;

public record PeopleAlsoAsk
{
    /// <summary>
    /// The question text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("question")]
    public string? Question { get; init; }

    /// <summary>
    /// Type of question result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// Answer snippet (for LINK type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snippet")]
    public string? Snippet { get; init; }

    /// <summary>
    /// Result title (for LINK type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Result URL (for LINK type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>
    /// AI Overview markdown content (for AIOVERVIEW type, when include.paaAioverview is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// Cited sources (for AIOVERVIEW type, when include.paaAioverview is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<SourcePeopleAlsoAsk>? Sources { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect — the sibling link field holds the destination cloro resolved it to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PeopleAlsoAsk? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Question.ValueEquals(other.Question)
            && Type.ValueEquals(other.Type)
            && Snippet.ValueEquals(other.Snippet)
            && Title.ValueEquals(other.Title)
            && Link.ValueEquals(other.Link)
            && Markdown.ValueEquals(other.Markdown)
            && Sources.ValueEquals(other.Sources)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Question);
        hash.AddValue(Type);
        hash.AddValue(Snippet);
        hash.AddValue(Title);
        hash.AddValue(Link);
        hash.AddValue(Markdown);
        hash.AddValue(Sources);
        hash.AddValue(RedirectLink);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
