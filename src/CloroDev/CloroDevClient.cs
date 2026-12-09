using System.Net.Http;
using CloroDev.Api;
using CloroDev.Core;
using CloroDev.Core.Configuration;
using CloroDev.Core.Logging;
using CloroDev.Core.Models;

namespace CloroDev;

/// <summary>
/// Operations tagged Async from cloro's published OpenAPI definition (https://cloro.dev/docs/api-reference/openapi.json, re-fetched 2026-12-02 after cloro-dev/docs#248). Servers are those of the published definition., Operations tagged Countries from cloro's published OpenAPI definition (https://cloro.dev/docs/api-reference/openapi.json, re-fetched 2026-12-02 after cloro-dev/docs#248). Servers are those of the published definition., Operations tagged Credits from cloro's published OpenAPI definition (https://cloro.dev/docs/api-reference/openapi.json, re-fetched 2026-12-02 after cloro-dev/docs#248). Servers are those of the published definition., Operations tagged Monitor from cloro's published OpenAPI definition (https://cloro.dev/docs/api-reference/openapi.json, re-fetched 2026-12-02 after cloro-dev/docs#248). Servers are those of the published definition., Operations tagged States from cloro's published OpenAPI definition (https://cloro.dev/docs/api-reference/openapi.json, re-fetched 2026-12-02 after cloro-dev/docs#248). Servers are those of the published definition.
/// </summary>
public sealed class CloroDevClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public CloroDevClient(HttpClient httpClient, CloroDevClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "CloroDevClient/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("CLORO_DEV_LOG"),
            "CloroDevClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Async Async => field ??= new Async(_rawClient, _server, _auth);

    public Countries Countries => field ??= new Countries(_rawClient, _server, _auth);

    public CreditsApi CreditsApi => field ??= new CreditsApi(_rawClient, _server, _auth);

    public MonitorApi MonitorApi => field ??= new MonitorApi(_rawClient, _server, _auth);

    public StatesApi StatesApi => field ??= new StatesApi(_rawClient, _server, _auth);
}
