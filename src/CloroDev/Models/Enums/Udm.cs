using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// Google's results tab to search. The only accepted value is <c>14</c>, the Web tab, which lists web links only. Any other value returns a <c>400</c>. Omit it for the default results page. With 'url', a <c>udm=14</c> in the URL does the same.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<Udm>))]
public sealed class Udm : OpenIntEnum<Udm>
{
    private Udm(long value) : base(value)
    {
    }

    public static readonly Udm Value14 = new(14L);

    public TResult Match<TResult>(Func<TResult> onValue14, Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value14 => onValue14(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue14, Action<long> otherwise)
    {
        if (this == Value14) onValue14();
        else otherwise(Value);
    }
}
