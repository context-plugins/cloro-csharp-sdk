using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

[JsonConverter(typeof(GoogleMonitorRequest2Converter))]
public record GoogleMonitorRequest2
{
    private readonly Optional<GoogleMonitorRequest2WithRequiredQuery> _googleMonitorRequest2WithRequiredQueryValue;

    private readonly Optional<GoogleMonitorRequest3GoogleMonitorRequest2> _googleMonitorRequest3GoogleMonitorRequest2Value;

    private readonly Optional<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery> _googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private GoogleMonitorRequest2(Optional<GoogleMonitorRequest2WithRequiredQuery> googleMonitorRequest2WithRequiredQueryValue,
        Optional<GoogleMonitorRequest3GoogleMonitorRequest2> googleMonitorRequest3GoogleMonitorRequest2Value,
        Optional<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery> googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue,
        Optional<UnknownArm> unknownValue)
    {
        _googleMonitorRequest2WithRequiredQueryValue = googleMonitorRequest2WithRequiredQueryValue;
        _googleMonitorRequest3GoogleMonitorRequest2Value = googleMonitorRequest3GoogleMonitorRequest2Value;
        _googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue =
            googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue;
        _unknownValue = unknownValue;
    }

    public static GoogleMonitorRequest2 GoogleMonitorRequest2WithRequiredQuery(GoogleMonitorRequest2WithRequiredQuery value) =>
        new(Optional<GoogleMonitorRequest2WithRequiredQuery>.Some(value), default, default, default);

    public static GoogleMonitorRequest2 GoogleMonitorRequest3GoogleMonitorRequest2(GoogleMonitorRequest3GoogleMonitorRequest2 value) =>
        new(default, Optional<GoogleMonitorRequest3GoogleMonitorRequest2>.Some(value), default, default);

    public static GoogleMonitorRequest2 GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery value) =>
        new(
            default,
            default,
            Optional<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery>.Some(value),
            default);

    internal static GoogleMonitorRequest2 Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGoogleMonitorRequest2WithRequiredQuery([NotNullWhen(true)] out GoogleMonitorRequest2WithRequiredQuery? value) =>
        _googleMonitorRequest2WithRequiredQueryValue.TryGetValue(out value);

    public bool TryGetGoogleMonitorRequest3GoogleMonitorRequest2([NotNullWhen(true)] out GoogleMonitorRequest3GoogleMonitorRequest2? value) =>
        _googleMonitorRequest3GoogleMonitorRequest2Value.TryGetValue(out value);

    public bool TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery([NotNullWhen(true)] out GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery? value) =>
        _googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator GoogleMonitorRequest2(GoogleMonitorRequest2WithRequiredQuery value) =>
        GoogleMonitorRequest2WithRequiredQuery(value);

    public static implicit operator GoogleMonitorRequest2(GoogleMonitorRequest3GoogleMonitorRequest2 value) =>
        GoogleMonitorRequest3GoogleMonitorRequest2(value);

    public static implicit operator GoogleMonitorRequest2(GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery value) =>
        GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(value);

    public TResult Match<TResult>(Func<GoogleMonitorRequest2WithRequiredQuery, TResult> onGoogleMonitorRequest2WithRequiredQuery,
        Func<GoogleMonitorRequest3GoogleMonitorRequest2, TResult> onGoogleMonitorRequest3GoogleMonitorRequest2,
        Func<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery, TResult> onGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGoogleMonitorRequest2WithRequiredQuery(
                out var googleMonitorRequest2WithRequiredQueryValue) => onGoogleMonitorRequest2WithRequiredQuery(
                googleMonitorRequest2WithRequiredQueryValue),
            _ when TryGetGoogleMonitorRequest3GoogleMonitorRequest2(
                out var googleMonitorRequest3GoogleMonitorRequest2Value) => onGoogleMonitorRequest3GoogleMonitorRequest2(
                googleMonitorRequest3GoogleMonitorRequest2Value),
            _ when TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
                out var googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue) => onGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
                googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(GoogleMonitorRequest2)} holds no value.")
        };

    public void Match(Action<GoogleMonitorRequest2WithRequiredQuery> onGoogleMonitorRequest2WithRequiredQuery,
        Action<GoogleMonitorRequest3GoogleMonitorRequest2> onGoogleMonitorRequest3GoogleMonitorRequest2,
        Action<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery> onGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery,
        Action<JsonElement> otherwise)
    {
        if (TryGetGoogleMonitorRequest2WithRequiredQuery(
            out var googleMonitorRequest2WithRequiredQueryValue)) onGoogleMonitorRequest2WithRequiredQuery(
            googleMonitorRequest2WithRequiredQueryValue);
        else if (TryGetGoogleMonitorRequest3GoogleMonitorRequest2(
            out var googleMonitorRequest3GoogleMonitorRequest2Value)) onGoogleMonitorRequest3GoogleMonitorRequest2(
            googleMonitorRequest3GoogleMonitorRequest2Value);
        else if (TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
            out var googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue)) onGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
            googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(GoogleMonitorRequest2)} holds no value.");
    }

    public virtual bool Equals(GoogleMonitorRequest2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGoogleMonitorRequest2WithRequiredQuery(
                out var value) => other.TryGetGoogleMonitorRequest2WithRequiredQuery(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleMonitorRequest3GoogleMonitorRequest2(
                out var value) => other.TryGetGoogleMonitorRequest3GoogleMonitorRequest2(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
                out var value) => other.TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetGoogleMonitorRequest2WithRequiredQuery(out var googleMonitorRequest2WithRequiredQueryValue))
        {
            hash.Add(0);
            hash.AddValue(googleMonitorRequest2WithRequiredQueryValue);
        }
        else if (TryGetGoogleMonitorRequest3GoogleMonitorRequest2(
            out var googleMonitorRequest3GoogleMonitorRequest2Value))
        {
            hash.Add(1);
            hash.AddValue(googleMonitorRequest3GoogleMonitorRequest2Value);
        }
        else if (TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
            out var googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue))
        {
            hash.Add(2);
            hash.AddValue(googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class GoogleMonitorRequest2Converter : JsonConverter<GoogleMonitorRequest2>
{
    public override GoogleMonitorRequest2 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequest2WithRequiredQuery>(
            root,
            options,
            out var googleMonitorRequest2WithRequiredQueryValue))
        {
            return GoogleMonitorRequest2.GoogleMonitorRequest2WithRequiredQuery(
                googleMonitorRequest2WithRequiredQueryValue);
        }
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequest3GoogleMonitorRequest2>(
            root,
            options,
            out var googleMonitorRequest3GoogleMonitorRequest2Value))
        {
            return GoogleMonitorRequest2.GoogleMonitorRequest3GoogleMonitorRequest2(
                googleMonitorRequest3GoogleMonitorRequest2Value);
        }
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery>(
            root,
            options,
            out var googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue))
        {
            return GoogleMonitorRequest2.GoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
                googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue);
        }
        return GoogleMonitorRequest2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, GoogleMonitorRequest2 value, JsonSerializerOptions options)
    {
        if (value.TryGetGoogleMonitorRequest2WithRequiredQuery(out var googleMonitorRequest2WithRequiredQueryValue))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequest2WithRequiredQueryValue, options);
        }
        else if (value.TryGetGoogleMonitorRequest3GoogleMonitorRequest2(
            out var googleMonitorRequest3GoogleMonitorRequest2Value))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequest3GoogleMonitorRequest2Value, options);
        }
        else if (value.TryGetGoogleMonitorRequest3GoogleMonitorRequest2WithOptionalQuery(
            out var googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequest3GoogleMonitorRequest2WithOptionalQueryValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(GoogleMonitorRequest2)} contains no valid value to serialize.");
        }
    }
}
