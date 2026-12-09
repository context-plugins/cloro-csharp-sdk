using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// Type of question result
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type4>))]
public sealed class Type4 : OpenStringEnum<Type4>
{
    private Type4(string value) : base(value)
    {
    }

    public static readonly Type4 Aioverview = new("AIOVERVIEW");

    public static readonly Type4 Link = new("LINK");

    public static readonly Type4 Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onAioverview,
        Func<TResult> onLink,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aioverview => onAioverview(),
            _ when this == Link => onLink(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onAioverview, Action onLink, Action onUnknown, Action<string> otherwise)
    {
        if (this == Aioverview) onAioverview();
        else if (this == Link) onLink();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
