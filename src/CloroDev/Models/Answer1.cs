using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// The web answer (a passage, a list or a table from a website) that Google shows when the user expands the facet. Present only when Google sends it with the page. Most answers are not returned, because Google loads them only when the user expands the facet.
/// </summary>
public record Answer1
{
    /// <summary>
    /// Title of the source page
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL of the source page
    /// </summary>
    [JsonPropertyName("link")]
    public required string Link
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    /// <summary>
    /// The source's URL as Google shows it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayedLink")]
    public string? DisplayedLink { get; init; }

    /// <summary>
    /// A short answer, or the title of a list or table
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("heading")]
    public string? Heading { get; init; }

    /// <summary>
    /// The passage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snippet")]
    public string? Snippet { get; init; }

    /// <summary>
    /// The items, when the answer is a list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list")]
    public IReadOnlyList<string>? List { get; init; }

    /// <summary>
    /// The rows, header row first, when the answer is a table
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("table")]
    public IReadOnlyList<IReadOnlyList<string>>? Table { get; init; }

    /// <summary>
    /// The date Google shows for the source, as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Answer1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Link.ValueEquals(other.Link)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && DisplayedLink.ValueEquals(other.DisplayedLink)
            && Heading.ValueEquals(other.Heading)
            && Snippet.ValueEquals(other.Snippet)
            && List.ValueEquals(other.List)
            && Table.ValueEquals(other.Table)
            && Date.ValueEquals(other.Date)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Link);
        hash.AddValue(RedirectLink);
        hash.AddValue(DisplayedLink);
        hash.AddValue(Heading);
        hash.AddValue(Snippet);
        hash.AddValue(List);
        hash.AddValue(Table);
        hash.AddValue(Date);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
