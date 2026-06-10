using Application.Interfaces;

namespace Infrastructure.Services;

/*
 * BCrypt implementation of IPasswordHasher — used at login and seeding.
 */
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
