<!-- Generated file — do not edit; regenerated with the SDK. -->

# Countries — operations

Accessor: `client.Countries` · Source: `src/CloroDev/Api/Countries.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCountries

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCountries(GetCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `model` ← `Model`
- **Returns**: `IReadOnlyList<string>`
- **Error**: `ApiException<GetCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [400] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [401] · `TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value)` [404] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [429] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCountriesRequest` | `src/CloroDev/Requests/Countries/GetCountriesRequest.cs` |
| `ModelGetCountries` | `src/CloroDev/Models/Enums/ModelGetCountries.cs` |
| `GetCountriesError` | `src/CloroDev/Errors/GetCountriesError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `NotFoundError` | `src/CloroDev/Models/NotFoundError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

