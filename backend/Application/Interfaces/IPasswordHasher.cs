namespace Application.Interfaces;

/* Hash and verify merchandiser passwords (Bcrypt in Infrastructure) */
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
