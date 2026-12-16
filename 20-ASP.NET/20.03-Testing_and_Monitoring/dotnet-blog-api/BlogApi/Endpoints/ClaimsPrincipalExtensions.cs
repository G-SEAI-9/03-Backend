using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace BlogApi.Endpoints;

// Geprüfter User → "sub" als Text → User-Id als Guid
// Fehlende oder ungültige Id → Exception
public static class ClaimsPrincipalExtensions
{
    // "sub" bleibt "sub", weil MapInboundClaims ausgeschaltet ist.
    // * Extension Method
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id)
            ? id
            : throw new InvalidOperationException("The token has no valid 'sub' claim.");
    }
}
