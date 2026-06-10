using Application.Auth.Models;
using MediatR;

namespace Application.Auth.CQRS.Commands.Login;

/* MediatR command — validate merchandiser credentials */
public record LoginCommand(string Username, string Password) : IRequest<LoginResult?>;
