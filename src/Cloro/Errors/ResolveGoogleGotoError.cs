using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Cloro.Core.ErrorResponse;
using Cloro.Core.Models;
using Cloro.Models;

namespace Cloro.Errors;

public sealed class ResolveGoogleGotoError : ApiError
{
    private readonly Optional<AuthenticationErrorCloroDevMonitorApi> _authenticationErrorCloroDevMonitorApiValue;

    private readonly Optional<ExternalServiceError> _externalServiceErrorValue;

    private readonly Optional<InternalErrorCloroDevCountriesApi> _internalErrorCloroDevCountriesApiValue;

    private readonly Optional<RateLimitErrorCloroDevMonitorApi> _rateLimitErrorCloroDevMonitorApiValue;

    private readonly Optional<ValidationErrorCloroDevMonitorApi> _validationErrorCloroDevMonitorApiValue;

    private ResolveGoogleGotoError(Optional<AuthenticationErrorCloroDevMonitorApi> authenticationErrorCloroDevMonitorApiValue,
        Optional<ExternalServiceError> externalServiceErrorValue,
        Optional<InternalErrorCloroDevCountriesApi> internalErrorCloroDevCountriesApiValue,
        Optional<RateLimitErrorCloroDevMonitorApi> rateLimitErrorCloroDevMonitorApiValue,
        Optional<ValidationErrorCloroDevMonitorApi> validationErrorCloroDevMonitorApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authenticationErrorCloroDevMonitorApiValue = authenticationErrorCloroDevMonitorApiValue;
        _externalServiceErrorValue = externalServiceErrorValue;
        _internalErrorCloroDevCountriesApiValue = internalErrorCloroDevCountriesApiValue;
        _rateLimitErrorCloroDevMonitorApiValue = rateLimitErrorCloroDevMonitorApiValue;
        _validationErrorCloroDevMonitorApiValue = validationErrorCloroDevMonitorApiValue;
    }

    private static ResolveGoogleGotoError AsAuthenticationErrorCloroDevMonitorApi(AuthenticationErrorCloroDevMonitorApi value) =>
        new(Optional<AuthenticationErrorCloroDevMonitorApi>.Some(value), default, default, default, default, default);

    private static ResolveGoogleGotoError AsExternalServiceError(ExternalServiceError value) =>
        new(default, Optional<ExternalServiceError>.Some(value), default, default, default, default);

    private static ResolveGoogleGotoError AsInternalErrorCloroDevCountriesApi(InternalErrorCloroDevCountriesApi value) =>
        new(default, default, Optional<InternalErrorCloroDevCountriesApi>.Some(value), default, default, default);

    private static ResolveGoogleGotoError AsRateLimitErrorCloroDevMonitorApi(RateLimitErrorCloroDevMonitorApi value) =>
        new(default, default, default, Optional<RateLimitErrorCloroDevMonitorApi>.Some(value), default, default);

    private static ResolveGoogleGotoError AsValidationErrorCloroDevMonitorApi(ValidationErrorCloroDevMonitorApi value) =>
        new(default, default, default, default, Optional<ValidationErrorCloroDevMonitorApi>.Some(value), default);

    private static ResolveGoogleGotoError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value) =>
        _authenticationErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public bool TryGetExternalServiceError([NotNullWhen(true)] out ExternalServiceError? value) =>
        _externalServiceErrorValue.TryGetValue(out value);

    public bool TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value) =>
        _internalErrorCloroDevCountriesApiValue.TryGetValue(out value);

    public bool TryGetRateLimitErrorCloroDevMonitorApi([NotNullWhen(true)] out RateLimitErrorCloroDevMonitorApi? value) =>
        _rateLimitErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public bool TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value) =>
        _validationErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthenticationErrorCloroDevMonitorApi, TResult> onAuthenticationErrorCloroDevMonitorApi,
        Func<ExternalServiceError, TResult> onExternalServiceError,
        Func<InternalErrorCloroDevCountriesApi, TResult> onInternalErrorCloroDevCountriesApi,
        Func<RateLimitErrorCloroDevMonitorApi, TResult> onRateLimitErrorCloroDevMonitorApi,
        Func<ValidationErrorCloroDevMonitorApi, TResult> onValidationErrorCloroDevMonitorApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthenticationErrorCloroDevMonitorApi(
                out var authenticationErrorCloroDevMonitorApiValue) => onAuthenticationErrorCloroDevMonitorApi(
                authenticationErrorCloroDevMonitorApiValue),
            _ when TryGetExternalServiceError(out var externalServiceErrorValue) => onExternalServiceError(
                externalServiceErrorValue),
            _ when TryGetInternalErrorCloroDevCountriesApi(
                out var internalErrorCloroDevCountriesApiValue) => onInternalErrorCloroDevCountriesApi(
                internalErrorCloroDevCountriesApiValue),
            _ when TryGetRateLimitErrorCloroDevMonitorApi(
                out var rateLimitErrorCloroDevMonitorApiValue) => onRateLimitErrorCloroDevMonitorApi(
                rateLimitErrorCloroDevMonitorApiValue),
            _ when TryGetValidationErrorCloroDevMonitorApi(
                out var validationErrorCloroDevMonitorApiValue) => onValidationErrorCloroDevMonitorApi(
                validationErrorCloroDevMonitorApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ResolveGoogleGotoError)} holds no value.")
        };

    public void Match(Action<AuthenticationErrorCloroDevMonitorApi> onAuthenticationErrorCloroDevMonitorApi,
        Action<ExternalServiceError> onExternalServiceError,
        Action<InternalErrorCloroDevCountriesApi> onInternalErrorCloroDevCountriesApi,
        Action<RateLimitErrorCloroDevMonitorApi> onRateLimitErrorCloroDevMonitorApi,
        Action<ValidationErrorCloroDevMonitorApi> onValidationErrorCloroDevMonitorApi,
        Action<RawError> otherwise)
    {
        if (TryGetAuthenticationErrorCloroDevMonitorApi(
            out var authenticationErrorCloroDevMonitorApiValue)) onAuthenticationErrorCloroDevMonitorApi(
            authenticationErrorCloroDevMonitorApiValue);
        else if (TryGetExternalServiceError(out var externalServiceErrorValue)) onExternalServiceError(
            externalServiceErrorValue);
        else if (TryGetInternalErrorCloroDevCountriesApi(
            out var internalErrorCloroDevCountriesApiValue)) onInternalErrorCloroDevCountriesApi(
            internalErrorCloroDevCountriesApiValue);
        else if (TryGetRateLimitErrorCloroDevMonitorApi(
            out var rateLimitErrorCloroDevMonitorApiValue)) onRateLimitErrorCloroDevMonitorApi(
            rateLimitErrorCloroDevMonitorApiValue);
        else if (TryGetValidationErrorCloroDevMonitorApi(
            out var validationErrorCloroDevMonitorApiValue)) onValidationErrorCloroDevMonitorApi(
            validationErrorCloroDevMonitorApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ResolveGoogleGotoError)} holds no value.");
    }

    private static Task<ResolveGoogleGotoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationErrorCloroDevMonitorApi>().As(AsValidationErrorCloroDevMonitorApi),
            401 => response.Json<AuthenticationErrorCloroDevMonitorApi>().As(AsAuthenticationErrorCloroDevMonitorApi),
            429 => response.Json<RateLimitErrorCloroDevMonitorApi>().As(AsRateLimitErrorCloroDevMonitorApi),
            500 => response.Json<InternalErrorCloroDevCountriesApi>().As(AsInternalErrorCloroDevCountriesApi),
            502 => response.Json<ExternalServiceError>().As(AsExternalServiceError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ResolveGoogleGotoError> Response { get; } = new(Create);
}
