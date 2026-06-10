using System.Text;
using Application.Interfaces;

namespace Infrastructure.Identity;

/*
 * Simple session token for mobile login (assignment scope — not full JWT).
 * Encodes merchandiserId + username + timestamp as Base64.
 */
public class JwtService : ISessionTokenService
{
    public string GenerateToken(int merchandiserId, string username)
    {
        var payload = $"{merchandiserId}:{username}:{DateTime.UtcNow:O}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
    }
}
