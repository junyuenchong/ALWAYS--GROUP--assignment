namespace Application.Interfaces;

/* Issues JWT/session token after successful login */
public interface ISessionTokenService
{
    string GenerateToken(int merchandiserId, string username);
}
