import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/network/api_client.dart';
import 'models/login_response_model.dart';

final authApiProvider = Provider<AuthApi>((ref) {
  return AuthApi(ref.watch(apiClientProvider));
});

/*
 * Auth API — talks to POST /api/auth/login.
 * Merchandisers log in here before starting any survey work.
 */
class AuthApi {
  AuthApi(this._client);

  final ApiClient _client;

  // Returns merchandiser profile + assigned outlet after successful login
  Future<LoginResponseModel> login(String username, String password) async {
    final data = await _client.post(
      '/api/auth/login',
      data: {'username': username, 'password': password},
    );
    return LoginResponseModel.fromJson(data);
  }
}
