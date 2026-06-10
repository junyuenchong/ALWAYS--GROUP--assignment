namespace Api.DTOs.Auth.Responses;

/*
 * Successful login payload returned to the mobile app.
 * Token is stored on device; outlet info drives default survey outlet.
 */
public record LoginResponse(
    int MerchandiserId,
    string FullName,
    int AssignedOutletId,
    string AssignedOutletName,
    string Token);
