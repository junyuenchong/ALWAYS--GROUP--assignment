import 'package:dio/dio.dart';
import 'api_exception.dart';

/*
 * Turns any error into a short, friendly sentence for merchandisers.
 * Use this everywhere in the UI instead of showing raw exception text.
 */
class ErrorMessages {
  ErrorMessages._();

  static const unexpected =
      'Something went wrong. Please try again in a moment.';

  static const networkUnreachable =
      'Cannot reach the server. Check your internet or make sure the API is running.';

  static const requestTimeout =
      'The request took too long. Please check your connection and try again.';

  static const badRequest =
      'Please check your information and try again.';

  static const unauthorized =
      'Incorrect username or password. Please try again.';

  static const notFound =
      'The item you requested was not found.';

  static const serverError =
      'Something went wrong on the server. Please try again later.';

  /// Main entry point — pass any caught error from providers or pages.
  static String from(Object? error) {
    if (error == null) return unexpected;
    if (error is ApiException) return error.message;
    if (error is DioException) return fromDio(error);
    final text = error.toString();
    if (_looksTechnical(text)) return unexpected;
    return text;
  }

  static String fromDio(DioException e) {
    final backend = extractBackendMessage(e.response?.data);
    if (backend != null) return backend;

    return switch (e.type) {
      DioExceptionType.connectionTimeout ||
      DioExceptionType.sendTimeout ||
      DioExceptionType.receiveTimeout =>
        requestTimeout,
      DioExceptionType.connectionError => networkUnreachable,
      DioExceptionType.cancel => 'Request was cancelled.',
      DioExceptionType.badResponse => _forStatusCode(e.response?.statusCode),
      _ => networkUnreachable,
    };
  }

  /// Reads backend JSON — supports { "error": "..." } and ProblemDetails { "title": "..." }.
  static String? extractBackendMessage(dynamic data) {
    if (data is Map) {
      for (final key in ['error', 'message', 'title']) {
        final value = data[key]?.toString().trim();
        if (value != null && value.isNotEmpty && !_looksTechnical(value)) {
          return value;
        }
      }
    }
    if (data is String) {
      final trimmed = data.trim();
      if (trimmed.isNotEmpty && !_looksTechnical(trimmed)) return trimmed;
    }
    return null;
  }

  static String _forStatusCode(int? status) {
    if (status == null) return unexpected;
    if (status == 400) return badRequest;
    if (status == 401) return unauthorized;
    if (status == 404) return notFound;
    if (status >= 500 && status < 600) return serverError;
    return unexpected;
  }

  static bool _looksTechnical(String text) {
    final lower = text.toLowerCase();
    return lower.contains('exception') ||
        lower.contains('stacktrace') ||
        lower.contains('dioexception') ||
        lower.contains('socketexception') ||
        text.length > 220;
  }
}
