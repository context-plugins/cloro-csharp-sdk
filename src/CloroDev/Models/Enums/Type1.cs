using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// Discriminator for the underlying citation event: <c>searchResult</c> for inline search citations, <c>groupedWebpage</c> for grouped-webpage cards.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed class Type1 : OpenStringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 SearchResult = new("searchResult");

    public static readonly Type1 GroupedWebpage = new("groupedWebpage");

    public TResult Match<TResult>(Func<TResult> onSearchResult,
        Func<TResult> onGroupedWebpage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SearchResult => onSearchResult(),
            _ when this == GroupedWebpage => onGroupedWebpage(),
            _ => otherwise(Value)
        };

    public void Match(Action onSearchResult, Action onGroupedWebpage, Action<string> otherwise)
    {
        if (this == SearchResult) onSearchResult();
        else if (this == GroupedWebpage) onGroupedWebpage();
        else otherwise(Value);
    }
}
