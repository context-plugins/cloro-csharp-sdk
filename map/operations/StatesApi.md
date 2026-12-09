<!-- Generated file — do not edit; regenerated with the SDK. -->

# StatesApi — operations

Accessor: `client.StatesApi` · Source: `src/CloroDev/Api/StatesApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStates

- **Auth**: `options.BearerAuth`
- **Signature**: `GetStates(GetStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Country`
- **Query params (wire ← C#)**: `country` ← `Country`
- **Returns**: `IReadOnlyList<V1StatesResponse>`
- **Error**: `ApiException<GetStatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [400] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [401] · `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [429] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatesRequest` | `src/CloroDev/Requests/StatesApi/GetStatesRequest.cs` |
| `V1StatesResponse` | `src/CloroDev/Models/V1StatesResponse.cs` |
| `GetStatesError` | `src/CloroDev/Errors/GetStatesError.cs` |
| `ValidationError` | `src/CloroDev/Models/ValidationError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

