using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BlogApi.Endpoints;

namespace BlogApi.Tests;

// * Ziel: User-Id als Text im sub-Claim ablegen.
// GetUserId → dieselbe Id als Guid.
public class ClaimsPrincipalTests
{
    [Fact]
    public void GetUserId_ReturnsCorrectId()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Guid → Text im Claim → Identität → User
        var user = new ClaimsPrincipal(
            new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())])
        );

        // Act
        var result = user.GetUserId();

        // Assert
        Assert.Equal(userId, result);
    }
}
