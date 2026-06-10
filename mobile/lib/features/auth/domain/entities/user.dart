/*
 * Logged-in merchandiser — domain object used by auth state.
 * Built from LoginResponseModel after a successful API login.
 */
class User {
  final int merchandiserId;
  final String fullName;
  final int assignedOutletId;
  final String assignedOutletName;
  final String token;

  const User({
    required this.merchandiserId,
    required this.fullName,
    required this.assignedOutletId,
    required this.assignedOutletName,
    required this.token,
  });
}
