namespace Application.Auth.Models;

/*
 * Result returned by LoginCommandHandler before Api maps to LoginResponse DTO.
 */
public record LoginResult(
    int MerchandiserId,
    string FullName,
    int AssignedOutletId,
    string AssignedOutletName,
    string Token);
