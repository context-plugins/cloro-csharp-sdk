using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

[JsonConverter(typeof(GoogleNewsMonitorRequestMonitorGoogleNewsAnyOfConverter))]
public record GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf
{
    private readonly Optional<GoogleNewsMonitorRequest> _googleNewsMonitorRequestValue;

    private readonly Optional<GoogleNewsMonitorRequestMonitorGoogleNews> _googleNewsMonitorRequestMonitorGoogleNewsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf(Optional<GoogleNewsMonitorRequest> googleNewsMonitorRequestValue,
        Optional<GoogleNewsMonitorRequestMonitorGoogleNews> googleNewsMonitorRequestMonitorGoogleNewsValue,
        Optional<UnknownArm> unknownValue)
    {
        _googleNewsMonitorRequestValue = googleNewsMonitorRequestValue;
        _googleNewsMonitorRequestMonitorGoogleNewsValue = googleNewsMonitorRequestMonitorGoogleNewsValue;
        _unknownValue = unknownValue;
    }

    public static GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf GoogleNewsMonitorRequest(GoogleNewsMonitorRequest value) =>
        new(Optional<GoogleNewsMonitorRequest>.Some(value), default, default);

    public static GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf GoogleNewsMonitorRequestMonitorGoogleNews(GoogleNewsMonitorRequestMonitorGoogleNews value) =>
        new(default, Optional<GoogleNewsMonitorRequestMonitorGoogleNews>.Some(value), default);

    internal static GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGoogleNewsMonitorRequest([NotNullWhen(true)] out GoogleNewsMonitorRequest? value) =>
        _googleNewsMonitorRequestValue.TryGetValue(out value);

    public bool TryGetGoogleNewsMonitorRequestMonitorGoogleNews([NotNullWhen(true)] out GoogleNewsMonitorRequestMonitorGoogleNews? value) =>
        _googleNewsMonitorRequestMonitorGoogleNewsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf(GoogleNewsMonitorRequest value) =>
        GoogleNewsMonitorRequest(value);

    public static implicit operator GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf(GoogleNewsMonitorRequestMonitorGoogleNews value) =>
        GoogleNewsMonitorRequestMonitorGoogleNews(value);

    public TResult Match<TResult>(Func<GoogleNewsMonitorRequest, TResult> onGoogleNewsMonitorRequest,
        Func<GoogleNewsMonitorRequestMonitorGoogleNews, TResult> onGoogleNewsMonitorRequestMonitorGoogleNews,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGoogleNewsMonitorRequest(out var googleNewsMonitorRequestValue) => onGoogleNewsMonitorRequest(
                googleNewsMonitorRequestValue),
            _ when TryGetGoogleNewsMonitorRequestMonitorGoogleNews(
                out var googleNewsMonitorRequestMonitorGoogleNewsValue) => onGoogleNewsMonitorRequestMonitorGoogleNews(
                googleNewsMonitorRequestMonitorGoogleNewsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf)} holds no value.")
        };

    public void Match(Action<GoogleNewsMonitorRequest> onGoogleNewsMonitorRequest,
        Action<GoogleNewsMonitorRequestMonitorGoogleNews> onGoogleNewsMonitorRequestMonitorGoogleNews,
        Action<JsonElement> otherwise)
    {
        if (TryGetGoogleNewsMonitorRequest(out var googleNewsMonitorRequestValue)) onGoogleNewsMonitorRequest(
            googleNewsMonitorRequestValue);
        else if (TryGetGoogleNewsMonitorRequestMonitorGoogleNews(
            out var googleNewsMonitorRequestMonitorGoogleNewsValue)) onGoogleNewsMonitorRequestMonitorGoogleNews(
            googleNewsMonitorRequestMonitorGoogleNewsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf)} holds no value.");
    }

    public virtual bool Equals(GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGoogleNewsMonitorRequest(out var value) => other.TryGetGoogleNewsMonitorRequest(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleNewsMonitorRequestMonitorGoogleNews(
                out var value) => other.TryGetGoogleNewsMonitorRequestMonitorGoogleNews(out var otherValue)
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

        if (TryGetGoogleNewsMonitorRequest(out var googleNewsMonitorRequestValue))
        {
            hash.Add(0);
            hash.AddValue(googleNewsMonitorRequestValue);
        }
        else if (TryGetGoogleNewsMonitorRequestMonitorGoogleNews(
            out var googleNewsMonitorRequestMonitorGoogleNewsValue))
        {
            hash.Add(1);
            hash.AddValue(googleNewsMonitorRequestMonitorGoogleNewsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class GoogleNewsMonitorRequestMonitorGoogleNewsAnyOfConverter : JsonConverter<GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf>
{
    public override GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<GoogleNewsMonitorRequest>(
            root,
            options,
            out var googleNewsMonitorRequestValue))
        {
            return GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf.GoogleNewsMonitorRequest(
                googleNewsMonitorRequestValue);
        }
        if (JsonSerializer.TryDeserialize<GoogleNewsMonitorRequestMonitorGoogleNews>(
            root,
            options,
            out var googleNewsMonitorRequestMonitorGoogleNewsValue))
        {
            return GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf.GoogleNewsMonitorRequestMonitorGoogleNews(
                googleNewsMonitorRequestMonitorGoogleNewsValue);
        }
        return GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetGoogleNewsMonitorRequest(out var googleNewsMonitorRequestValue))
        {
            JsonSerializer.Serialize(writer, googleNewsMonitorRequestValue, options);
        }
        else if (value.TryGetGoogleNewsMonitorRequestMonitorGoogleNews(
            out var googleNewsMonitorRequestMonitorGoogleNewsValue))
        {
            JsonSerializer.Serialize(writer, googleNewsMonitorRequestMonitorGoogleNewsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf)} contains no valid value to serialize.");
        }
    }
}
