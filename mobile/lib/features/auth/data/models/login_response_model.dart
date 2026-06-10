import '../../domain/entities/user.dart';

/*
 * JSON shape returned by POST /api/auth/login.
 * Maps API response into a domain User for the app state.
 */
class LoginResponseModel {
  final int merchandiserId;
  final String fullName;
  final int assignedOutletId;
  final String assignedOutletName;
  final String token;

  LoginResponseModel({
    required this.merchandiserId,
    required this.fullName,
    required this.assignedOutletId,
    required this.assignedOutletName,
    required this.token,
  });

  factory LoginResponseModel.fromJson(Map<String, dynamic> json) =>
      LoginResponseModel(
        merchandiserId: json['merchandiserId'] as int,
        fullName: json['fullName'] as String,
        assignedOutletId: json['assignedOutletId'] as int,
        assignedOutletName: json['assignedOutletName'] as String,
        token: json['token'] as String,
      );

  // Convert API model to clean domain object used by Riverpod
  User toEntity() => User(
        merchandiserId: merchandiserId,
        fullName: fullName,
        assignedOutletId: assignedOutletId,
        assignedOutletName: assignedOutletName,
        token: token,
      );
}
