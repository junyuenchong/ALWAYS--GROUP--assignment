import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/errors/api_exception.dart';
import '../../../core/storage/secure_storage.dart';
import '../domain/entities/user.dart';
import 'auth_api.dart';

final authRepositoryProvider = Provider<AuthRepository>((ref) {
  return AuthRepository(
    ref.watch(authApiProvider),
    ref.watch(secureStorageProvider),
  );
});

/*
 * Auth repository — bridges API login with local token storage.
 * Presentation layer should call this, not AuthApi directly.
 */
class AuthRepository {
  AuthRepository(this._api, this._storage);

  final AuthApi _api;
  final SecureStorage _storage;

  Future<User> login(String username, String password) async {
    try {
      final model = await _api.login(username, password);
      // Keep token on device so we can attach it to future requests later
      await _storage.saveToken(model.token);
      return model.toEntity();
    } on ApiException {
      rethrow;
    }
  }

  // Clear saved token when merchandiser logs out
  Future<void> logout() => _storage.clearToken();
}
