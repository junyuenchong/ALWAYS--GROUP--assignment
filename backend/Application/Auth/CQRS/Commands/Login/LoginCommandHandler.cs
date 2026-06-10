using Application.Auth.Models;
using Application.Common;
using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Auth.CQRS.Commands.Login;

/*
 * Login handler — checks username/password and issues a session token.
 * Returns null for invalid credentials (controller maps to 401).
 */
public class LoginCommandHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher,
    ISessionTokenService sessionTokenService)
    : IRequestHandler<LoginCommand, LoginResult?>
{
    public async Task<LoginResult?> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var username = command.Username.NormalizeUsername();

        var merchandiser = await db.Merchandisers
            .AsNoTracking()
            .Where(m => m.Username == username && m.IsActive)
            .Select(m => new
            {
                m.Id,
                m.FullName,
                m.Username,
                m.PasswordHash,
                m.AssignedOutletId,
                AssignedOutletName = m.AssignedOutlet.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (merchandiser is null)
            return null;

        // Bcrypt verify — same flow for wrong username and wrong password
        if (!passwordHasher.Verify(command.Password, merchandiser.PasswordHash))
            return null;

        var token = sessionTokenService.GenerateToken(merchandiser.Id, merchandiser.Username);

        return new LoginResult(
            merchandiser.Id,
            merchandiser.FullName,
            merchandiser.AssignedOutletId,
            merchandiser.AssignedOutletName,
            token);
    }
}
