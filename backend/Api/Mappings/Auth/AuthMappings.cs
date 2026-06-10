using Api.DTOs.Auth.Requests;
using Api.DTOs.Auth.Responses;
using Application.Auth.CQRS.Commands.Login;
using Application.Auth.Models;

namespace Api.Mappings.Auth;

/*
 * Maps auth HTTP DTOs ↔ Application commands/results.
 * Keeps controllers thin — no manual field copying in controller actions.
 */
public static class AuthMappings
{
    public static LoginCommand ToCommand(this LoginRequest dto) =>
        new(dto.Username, dto.Password);

    public static LoginResponse ToDto(this LoginResult result) =>
        new(result.MerchandiserId, result.FullName, result.AssignedOutletId, result.AssignedOutletName, result.Token);
}
