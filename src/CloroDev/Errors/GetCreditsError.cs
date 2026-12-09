using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CloroDev.Core.ErrorResponse;
using CloroDev.Core.Models;
using CloroDev.Models;

namespace CloroDev.Errors;

public sealed class GetCreditsError : ApiError
{
    private readonly Optional<IdempotencyConflictError> _idempotencyConflictErrorValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<RateLimitError1> _rateLimitError1Value;

    private GetCreditsError(Optional<IdempotencyConflictError> idempotencyConflictErrorValue,
        Optional<InternalError> internalErrorValue,
        Optional<RateLimitError1> rateLimitError1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _idempotencyConflictErrorValue = idempotencyConflictErrorValue;
        _internalErrorValue = internalErrorValue;
        _rateLimitError1Value = rateLimitError1Value;
    }

    private static GetCreditsError AsIdempotencyConflictError(IdempotencyConflictError value) =>
        new(Optional<IdempotencyConflictError>.Some(value), default, default, default);

    private static GetCreditsError AsInternalError(InternalError value) =>
        new(default, Optional<InternalError>.Some(value), default, default);

    private static GetCreditsError AsRateLimitError1(RateLimitError1 value) =>
        new(default, default, Optional<RateLimitError1>.Some(value), default);

    private static GetCreditsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value) =>
        _idempotencyConflictErrorValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError1([NotNullWhen(true)] out RateLimitError1? value) =>
        _rateLimitError1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<IdempotencyConflictError, TResult> onIdempotencyConflictError,
        Func<InternalError, TResult> onInternalError,
        Func<RateLimitError1, TResult> onRateLimitError1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue) => onIdempotencyConflictError(
                idempotencyConflictErrorValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetRateLimitError1(out var rateLimitError1Value) => onRateLimitError1(rateLimitError1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCreditsError)} holds no value.")
        };

    public void Match(Action<IdempotencyConflictError> onIdempotencyConflictError,
        Action<InternalError> onInternalError,
        Action<RateLimitError1> onRateLimitError1,
        Action<RawError> otherwise)
    {
        if (TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue)) onIdempotencyConflictError(
            idempotencyConflictErrorValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetRateLimitError1(out var rateLimitError1Value)) onRateLimitError1(rateLimitError1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCreditsError)} holds no value.");
    }

    private static Task<GetCreditsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<InternalError>().As(AsInternalError),
            429 => response.Json<RateLimitError1>().As(AsRateLimitError1),
            500 => response.Json<IdempotencyConflictError>().As(AsIdempotencyConflictError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCreditsError> Response { get; } = new(Create);
}
