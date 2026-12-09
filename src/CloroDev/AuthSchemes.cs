using CloroDev.Core;
using CloroDev.Core.Authentication;
using CloroDev.Core.Authentication.Bearer;

namespace CloroDev;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(CloroDevClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("CLORO_DEV_BEARER_AUTH"));
    }
}
