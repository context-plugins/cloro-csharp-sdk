using System;
using System.Text.Json.Serialization;
using Cloro.Core.Enum;

namespace Cloro.Models.Enums;

/// <summary>
/// Device type for search results
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceWithoutIos>))]
public sealed class DeviceWithoutIos : OpenStringEnum<DeviceWithoutIos>
{
    private DeviceWithoutIos(string value) : base(value)
    {
    }

    public static readonly DeviceWithoutIos Desktop = new("desktop");

    public static readonly DeviceWithoutIos Mobile = new("mobile");

    public TResult Match<TResult>(Func<TResult> onDesktop, Func<TResult> onMobile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Desktop => onDesktop(),
            _ when this == Mobile => onMobile(),
            _ => otherwise(Value)
        };

    public void Match(Action onDesktop, Action onMobile, Action<string> otherwise)
    {
        if (this == Desktop) onDesktop();
        else if (this == Mobile) onMobile();
        else otherwise(Value);
    }
}
