using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Cloro.Core.ErrorResponse;
using Cloro.Core.Models;
using Cloro.Models;

namespace Cloro.Errors;

public sealed class GetCreditsError : ApiError
{
    private readonly Optional<AuthenticationErrorCloroDevCreditsApi> _authenticationErrorCloroDevCreditsApiValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private GetCreditsError(Optional<AuthenticationErrorCloroDevCreditsApi> authenticationErrorCloroDevCreditsApiValue,
        Optional<InternalError> internalErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authenticationErrorCloroDevCreditsApiValue = authenticationErrorCloroDevCreditsApiValue;
        _internalErrorValue = internalErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
    }

    private static GetCreditsError AsAuthenticationErrorCloroDevCreditsApi(AuthenticationErrorCloroDevCreditsApi value) =>
        new(Optional<AuthenticationErrorCloroDevCreditsApi>.Some(value), default, default, default);

    private static GetCreditsError AsInternalError(InternalError value) =>
        new(default, Optional<InternalError>.Some(value), default, default);

    private static GetCreditsError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default);

    private static GetCreditsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthenticationErrorCloroDevCreditsApi([NotNullWhen(true)] out AuthenticationErrorCloroDevCreditsApi? value) =>
        _authenticationErrorCloroDevCreditsApiValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthenticationErrorCloroDevCreditsApi, TResult> onAuthenticationErrorCloroDevCreditsApi,
        Func<InternalError, TResult> onInternalError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthenticationErrorCloroDevCreditsApi(
                out var authenticationErrorCloroDevCreditsApiValue) => onAuthenticationErrorCloroDevCreditsApi(
                authenticationErrorCloroDevCreditsApiValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCreditsError)} holds no value.")
        };

    public void Match(Action<AuthenticationErrorCloroDevCreditsApi> onAuthenticationErrorCloroDevCreditsApi,
        Action<InternalError> onInternalError,
        Action<RateLimitError> onRateLimitError,
        Action<RawError> otherwise)
    {
        if (TryGetAuthenticationErrorCloroDevCreditsApi(
            out var authenticationErrorCloroDevCreditsApiValue)) onAuthenticationErrorCloroDevCreditsApi(
            authenticationErrorCloroDevCreditsApiValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCreditsError)} holds no value.");
    }

    private static Task<GetCreditsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<AuthenticationErrorCloroDevCreditsApi>().As(AsAuthenticationErrorCloroDevCreditsApi),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            500 => response.Json<InternalError>().As(AsInternalError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCreditsError> Response { get; } = new(Create);
}
