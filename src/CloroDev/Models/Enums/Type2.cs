using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// The control that ChatGPT shows for the question.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type2>))]
public sealed class Type2 : OpenStringEnum<Type2>
{
    private Type2(string value) : base(value)
    {
    }

    public static readonly Type2 Radio = new("radio");

    public static readonly Type2 Checkbox = new("checkbox");

    public static readonly Type2 Select = new("select");

    public static readonly Type2 Text = new("text");

    public static readonly Type2 Textarea = new("textarea");

    public static readonly Type2 Date = new("date");

    public TResult Match<TResult>(Func<TResult> onRadio,
        Func<TResult> onCheckbox,
        Func<TResult> onSelect,
        Func<TResult> onText,
        Func<TResult> onTextarea,
        Func<TResult> onDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Radio => onRadio(),
            _ when this == Checkbox => onCheckbox(),
            _ when this == Select => onSelect(),
            _ when this == Text => onText(),
            _ when this == Textarea => onTextarea(),
            _ when this == Date => onDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onRadio,
        Action onCheckbox,
        Action onSelect,
        Action onText,
        Action onTextarea,
        Action onDate,
        Action<string> otherwise)
    {
        if (this == Radio) onRadio();
        else if (this == Checkbox) onCheckbox();
        else if (this == Select) onSelect();
        else if (this == Text) onText();
        else if (this == Textarea) onTextarea();
        else if (this == Date) onDate();
        else otherwise(Value);
    }
}
