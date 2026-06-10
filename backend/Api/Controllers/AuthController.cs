using Api.Common;
using Api.DTOs.Auth.Requests;
using Api.Mappings.Auth;
using Application.Auth.CQRS.Commands.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/*
 * Auth feature — merchandiser login.
 * Mobile app calls POST /api/auth/login before any survey work.
 */
[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    /*
     * Validate username/password and return merchandiser profile + assigned outlet.
     * Returns 401 when credentials are wrong.
     */
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request.ToCommand(), cancellationToken);

        // Null means invalid credentials — do not leak whether username exists
        return result is null
            ? Unauthorized(new ApiErrorResponse(ApiErrorMessages.InvalidCredentials))
            : Ok(result.ToDto());
    }
}
