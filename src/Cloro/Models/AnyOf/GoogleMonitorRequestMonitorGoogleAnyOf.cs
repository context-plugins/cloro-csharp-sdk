using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

[JsonConverter(typeof(GoogleMonitorRequestMonitorGoogleAnyOfConverter))]
public record GoogleMonitorRequestMonitorGoogleAnyOf
{
    private readonly Optional<GoogleMonitorRequest> _googleMonitorRequestValue;

    private readonly Optional<GoogleMonitorRequestMonitorGoogle> _googleMonitorRequestMonitorGoogleValue;

    private readonly Optional<GoogleMonitorRequestMonitorGoogleWithOptionalQuery> _googleMonitorRequestMonitorGoogleWithOptionalQueryValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private GoogleMonitorRequestMonitorGoogleAnyOf(Optional<GoogleMonitorRequest> googleMonitorRequestValue,
        Optional<GoogleMonitorRequestMonitorGoogle> googleMonitorRequestMonitorGoogleValue,
        Optional<GoogleMonitorRequestMonitorGoogleWithOptionalQuery> googleMonitorRequestMonitorGoogleWithOptionalQueryValue,
        Optional<UnknownArm> unknownValue)
    {
        _googleMonitorRequestValue = googleMonitorRequestValue;
        _googleMonitorRequestMonitorGoogleValue = googleMonitorRequestMonitorGoogleValue;
        _googleMonitorRequestMonitorGoogleWithOptionalQueryValue =
            googleMonitorRequestMonitorGoogleWithOptionalQueryValue;
        _unknownValue = unknownValue;
    }

    public static GoogleMonitorRequestMonitorGoogleAnyOf GoogleMonitorRequest(GoogleMonitorRequest value) =>
        new(Optional<GoogleMonitorRequest>.Some(value), default, default, default);

    public static GoogleMonitorRequestMonitorGoogleAnyOf GoogleMonitorRequestMonitorGoogle(GoogleMonitorRequestMonitorGoogle value) =>
        new(default, Optional<GoogleMonitorRequestMonitorGoogle>.Some(value), default, default);

    public static GoogleMonitorRequestMonitorGoogleAnyOf GoogleMonitorRequestMonitorGoogleWithOptionalQuery(GoogleMonitorRequestMonitorGoogleWithOptionalQuery value) =>
        new(default, default, Optional<GoogleMonitorRequestMonitorGoogleWithOptionalQuery>.Some(value), default);

    internal static GoogleMonitorRequestMonitorGoogleAnyOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGoogleMonitorRequest([NotNullWhen(true)] out GoogleMonitorRequest? value) =>
        _googleMonitorRequestValue.TryGetValue(out value);

    public bool TryGetGoogleMonitorRequestMonitorGoogle([NotNullWhen(true)] out GoogleMonitorRequestMonitorGoogle? value) =>
        _googleMonitorRequestMonitorGoogleValue.TryGetValue(out value);

    public bool TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery([NotNullWhen(true)] out GoogleMonitorRequestMonitorGoogleWithOptionalQuery? value) =>
        _googleMonitorRequestMonitorGoogleWithOptionalQueryValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator GoogleMonitorRequestMonitorGoogleAnyOf(GoogleMonitorRequest value) =>
        GoogleMonitorRequest(value);

    public static implicit operator GoogleMonitorRequestMonitorGoogleAnyOf(GoogleMonitorRequestMonitorGoogle value) =>
        GoogleMonitorRequestMonitorGoogle(value);

    public static implicit operator GoogleMonitorRequestMonitorGoogleAnyOf(GoogleMonitorRequestMonitorGoogleWithOptionalQuery value) =>
        GoogleMonitorRequestMonitorGoogleWithOptionalQuery(value);

    public TResult Match<TResult>(Func<GoogleMonitorRequest, TResult> onGoogleMonitorRequest,
        Func<GoogleMonitorRequestMonitorGoogle, TResult> onGoogleMonitorRequestMonitorGoogle,
        Func<GoogleMonitorRequestMonitorGoogleWithOptionalQuery, TResult> onGoogleMonitorRequestMonitorGoogleWithOptionalQuery,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGoogleMonitorRequest(out var googleMonitorRequestValue) => onGoogleMonitorRequest(
                googleMonitorRequestValue),
            _ when TryGetGoogleMonitorRequestMonitorGoogle(
                out var googleMonitorRequestMonitorGoogleValue) => onGoogleMonitorRequestMonitorGoogle(
                googleMonitorRequestMonitorGoogleValue),
            _ when TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
                out var googleMonitorRequestMonitorGoogleWithOptionalQueryValue) => onGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
                googleMonitorRequestMonitorGoogleWithOptionalQueryValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(GoogleMonitorRequestMonitorGoogleAnyOf)} holds no value.")
        };

    public void Match(Action<GoogleMonitorRequest> onGoogleMonitorRequest,
        Action<GoogleMonitorRequestMonitorGoogle> onGoogleMonitorRequestMonitorGoogle,
        Action<GoogleMonitorRequestMonitorGoogleWithOptionalQuery> onGoogleMonitorRequestMonitorGoogleWithOptionalQuery,
        Action<JsonElement> otherwise)
    {
        if (TryGetGoogleMonitorRequest(out var googleMonitorRequestValue)) onGoogleMonitorRequest(
            googleMonitorRequestValue);
        else if (TryGetGoogleMonitorRequestMonitorGoogle(
            out var googleMonitorRequestMonitorGoogleValue)) onGoogleMonitorRequestMonitorGoogle(
            googleMonitorRequestMonitorGoogleValue);
        else if (TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
            out var googleMonitorRequestMonitorGoogleWithOptionalQueryValue)) onGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
            googleMonitorRequestMonitorGoogleWithOptionalQueryValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(GoogleMonitorRequestMonitorGoogleAnyOf)} holds no value.");
    }

    public virtual bool Equals(GoogleMonitorRequestMonitorGoogleAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGoogleMonitorRequest(out var value) => other.TryGetGoogleMonitorRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleMonitorRequestMonitorGoogle(
                out var value) => other.TryGetGoogleMonitorRequestMonitorGoogle(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
                out var value) => other.TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(out var otherValue)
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

        if (TryGetGoogleMonitorRequest(out var googleMonitorRequestValue))
        {
            hash.Add(0);
            hash.AddValue(googleMonitorRequestValue);
        }
        else if (TryGetGoogleMonitorRequestMonitorGoogle(out var googleMonitorRequestMonitorGoogleValue))
        {
            hash.Add(1);
            hash.AddValue(googleMonitorRequestMonitorGoogleValue);
        }
        else if (TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
            out var googleMonitorRequestMonitorGoogleWithOptionalQueryValue))
        {
            hash.Add(2);
            hash.AddValue(googleMonitorRequestMonitorGoogleWithOptionalQueryValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class GoogleMonitorRequestMonitorGoogleAnyOfConverter : JsonConverter<GoogleMonitorRequestMonitorGoogleAnyOf>
{
    public override GoogleMonitorRequestMonitorGoogleAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequest>(root, options, out var googleMonitorRequestValue))
        {
            return GoogleMonitorRequestMonitorGoogleAnyOf.GoogleMonitorRequest(googleMonitorRequestValue);
        }
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequestMonitorGoogle>(
            root,
            options,
            out var googleMonitorRequestMonitorGoogleValue))
        {
            return GoogleMonitorRequestMonitorGoogleAnyOf.GoogleMonitorRequestMonitorGoogle(
                googleMonitorRequestMonitorGoogleValue);
        }
        if (JsonSerializer.TryDeserialize<GoogleMonitorRequestMonitorGoogleWithOptionalQuery>(
            root,
            options,
            out var googleMonitorRequestMonitorGoogleWithOptionalQueryValue))
        {
            return GoogleMonitorRequestMonitorGoogleAnyOf.GoogleMonitorRequestMonitorGoogleWithOptionalQuery(
                googleMonitorRequestMonitorGoogleWithOptionalQueryValue);
        }
        return GoogleMonitorRequestMonitorGoogleAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        GoogleMonitorRequestMonitorGoogleAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetGoogleMonitorRequest(out var googleMonitorRequestValue))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequestValue, options);
        }
        else if (value.TryGetGoogleMonitorRequestMonitorGoogle(out var googleMonitorRequestMonitorGoogleValue))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequestMonitorGoogleValue, options);
        }
        else if (value.TryGetGoogleMonitorRequestMonitorGoogleWithOptionalQuery(
            out var googleMonitorRequestMonitorGoogleWithOptionalQueryValue))
        {
            JsonSerializer.Serialize(writer, googleMonitorRequestMonitorGoogleWithOptionalQueryValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(GoogleMonitorRequestMonitorGoogleAnyOf)} contains no valid value to serialize.");
        }
    }
}
