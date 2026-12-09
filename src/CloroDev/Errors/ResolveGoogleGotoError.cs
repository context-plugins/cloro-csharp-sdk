using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CloroDev.Core.ErrorResponse;
using CloroDev.Core.Models;
using CloroDev.Models;

namespace CloroDev.Errors;

public sealed class ResolveGoogleGotoError : ApiError
{
    private readonly Optional<ForbiddenError> _forbiddenErrorValue;

    private readonly Optional<IdempotencyConflictError> _idempotencyConflictErrorValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<NotFoundError> _notFoundErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<RateLimitError1> _rateLimitError1Value;

    private ResolveGoogleGotoError(Optional<ForbiddenError> forbiddenErrorValue,
        Optional<IdempotencyConflictError> idempotencyConflictErrorValue,
        Optional<InternalError> internalErrorValue,
        Optional<NotFoundError> notFoundErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<RateLimitError1> rateLimitError1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _forbiddenErrorValue = forbiddenErrorValue;
        _idempotencyConflictErrorValue = idempotencyConflictErrorValue;
        _internalErrorValue = internalErrorValue;
        _notFoundErrorValue = notFoundErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _rateLimitError1Value = rateLimitError1Value;
    }

    private static ResolveGoogleGotoError AsForbiddenError(ForbiddenError value) =>
        new(Optional<ForbiddenError>.Some(value), default, default, default, default, default, default);

    private static ResolveGoogleGotoError AsIdempotencyConflictError(IdempotencyConflictError value) =>
        new(default, Optional<IdempotencyConflictError>.Some(value), default, default, default, default, default);

    private static ResolveGoogleGotoError AsInternalError(InternalError value) =>
        new(default, default, Optional<InternalError>.Some(value), default, default, default, default);

    private static ResolveGoogleGotoError AsNotFoundError(NotFoundError value) =>
        new(default, default, default, Optional<NotFoundError>.Some(value), default, default, default);

    private static ResolveGoogleGotoError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static ResolveGoogleGotoError AsRateLimitError1(RateLimitError1 value) =>
        new(default, default, default, default, default, Optional<RateLimitError1>.Some(value), default);

    private static ResolveGoogleGotoError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value) =>
        _forbiddenErrorValue.TryGetValue(out value);

    public bool TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value) =>
        _idempotencyConflictErrorValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value) =>
        _notFoundErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError1([NotNullWhen(true)] out RateLimitError1? value) =>
        _rateLimitError1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ForbiddenError, TResult> onForbiddenError,
        Func<IdempotencyConflictError, TResult> onIdempotencyConflictError,
        Func<InternalError, TResult> onInternalError,
        Func<NotFoundError, TResult> onNotFoundError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<RateLimitError1, TResult> onRateLimitError1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetForbiddenError(out var forbiddenErrorValue) => onForbiddenError(forbiddenErrorValue),
            _ when TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue) => onIdempotencyConflictError(
                idempotencyConflictErrorValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetNotFoundError(out var notFoundErrorValue) => onNotFoundError(notFoundErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetRateLimitError1(out var rateLimitError1Value) => onRateLimitError1(rateLimitError1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ResolveGoogleGotoError)} holds no value.")
        };

    public void Match(Action<ForbiddenError> onForbiddenError,
        Action<IdempotencyConflictError> onIdempotencyConflictError,
        Action<InternalError> onInternalError,
        Action<NotFoundError> onNotFoundError,
        Action<RateLimitError> onRateLimitError,
        Action<RateLimitError1> onRateLimitError1,
        Action<RawError> otherwise)
    {
        if (TryGetForbiddenError(out var forbiddenErrorValue)) onForbiddenError(forbiddenErrorValue);
        else if (TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue)) onIdempotencyConflictError(
            idempotencyConflictErrorValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetNotFoundError(out var notFoundErrorValue)) onNotFoundError(notFoundErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetRateLimitError1(out var rateLimitError1Value)) onRateLimitError1(rateLimitError1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ResolveGoogleGotoError)} holds no value.");
    }

    private static Task<ResolveGoogleGotoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RateLimitError>().As(AsRateLimitError),
            401 => response.Json<ForbiddenError>().As(AsForbiddenError),
            403 => response.Json<InternalError>().As(AsInternalError),
            429 => response.Json<RateLimitError1>().As(AsRateLimitError1),
            500 => response.Json<IdempotencyConflictError>().As(AsIdempotencyConflictError),
            502 => response.Json<NotFoundError>().As(AsNotFoundError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ResolveGoogleGotoError> Response { get; } = new(Create);
}
