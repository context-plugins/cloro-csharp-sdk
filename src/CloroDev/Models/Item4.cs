using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Item4
{
    /// <summary>
    /// Position within the block (1-indexed)
    /// </summary>
    [JsonPropertyName("position")]
    public required double Position { get; init; }

    /// <summary>
    /// Title of the thread as shown
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL of the thread
    /// </summary>
    [JsonPropertyName("link")]
    public required string Link
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Site of the thread as shown (e.g. "Reddit", "Quora", "Facebook")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The line under the source, as shown, in page order. It usually holds the community, the number of comments or answers and the date. Google leaves out each item it has no value for, and the page does not label the items, so the place of an item in the list does not tell what it is (e.g. <c>["30+ answers", "2 years ago"]</c>, <c>["2 months ago"]</c>). The items keep the language and format of the SERP (e.g. "3y" on mobile).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    /// <summary>
    /// Whether the page shows the thread open
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// What Google shows when the thread is opened, in page order: the top answers of the thread, or, when Google has none to show, one excerpt of the thread. Google cuts long text with "...".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answers")]
    public IReadOnlyList<Answer>? Answers { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Item4? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && Title.ValueEquals(other.Title)
            && Link.ValueEquals(other.Link)
            && Source.ValueEquals(other.Source)
            && Extensions.ValueEquals(other.Extensions)
            && Expanded.ValueEquals(other.Expanded)
            && Answers.ValueEquals(other.Answers)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(Title);
        hash.AddValue(Link);
        hash.AddValue(Source);
        hash.AddValue(Extensions);
        hash.AddValue(Expanded);
        hash.AddValue(Answers);
        hash.AddValue(RedirectLink);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
