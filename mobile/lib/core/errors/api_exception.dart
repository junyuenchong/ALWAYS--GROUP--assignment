/*
 * Thrown when the backend returns an error or the network call fails.
 * [message] is always user-friendly — safe to show in SnackBars and forms.
 */
class ApiException implements Exception {
  final String message;
  final int? statusCode;

  ApiException(this.message, [this.statusCode]);

  @override
  String toString() => message;
}
