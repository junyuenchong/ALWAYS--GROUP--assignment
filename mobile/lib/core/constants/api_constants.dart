/*
 * API base URL for the .NET backend.
 * Change this when running on a real phone or desktop emulator.
 */
class ApiConstants {
  // Android emulator maps 10.0.2.2 to your PC localhost
  // iOS simulator / desktop: use 127.0.0.1
  // Physical device: use your machine LAN IP, e.g. 192.168.1.10
  static const String baseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://10.0.2.2:5000',
  );
}
