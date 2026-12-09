using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record OrganicResult1
{
    /// <summary>
    /// Position in search results (1-indexed)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public double? Position { get; init; }

    /// <summary>
    /// Title of the search result
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// URL of the search result. Empty when the link is not resolved yet: read <c>redirectLink</c> and resolve it with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>
    /// Formatted URL as displayed in search results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayedLink")]
    public string? DisplayedLink { get; init; }

    /// <summary>
    /// Text snippet describing the page content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snippet")]
    public string? Snippet { get; init; }

    /// <summary>
    /// Publication date if available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    /// <summary>
    /// Engagement counts that Google shows on video, social and forum results, such as views, comments or followers. Present only when Google shows them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    /// <summary>
    /// Page number this result appeared on (1-indexed)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public double? Page { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sitelinks")]
    public SitelinksOrganicResult1? Sitelinks { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readMore")]
    public ReadMoreOrganicResult1? ReadMore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganicResult1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && Title.ValueEquals(other.Title)
            && Link.ValueEquals(other.Link)
            && DisplayedLink.ValueEquals(other.DisplayedLink)
            && Snippet.ValueEquals(other.Snippet)
            && Date.ValueEquals(other.Date)
            && Extensions.ValueEquals(other.Extensions)
            && Page.ValueEquals(other.Page)
            && Sitelinks.ValueEquals(other.Sitelinks)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && ReadMore.ValueEquals(other.ReadMore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(Title);
        hash.AddValue(Link);
        hash.AddValue(DisplayedLink);
        hash.AddValue(Snippet);
        hash.AddValue(Date);
        hash.AddValue(Extensions);
        hash.AddValue(Page);
        hash.AddValue(Sitelinks);
        hash.AddValue(RedirectLink);
        hash.AddValue(ReadMore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
