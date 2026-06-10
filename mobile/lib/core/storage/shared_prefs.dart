import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

final sharedPrefsProvider = Provider<SharedPrefs>((ref) {
  throw UnimplementedError('Override sharedPrefsProvider in main.dart');
});

class SharedPrefs {
  SharedPrefs(this._prefs);

  final SharedPreferences _prefs;

  static Future<SharedPrefs> create() async {
    return SharedPrefs(await SharedPreferences.getInstance());
  }

  Future<bool> setString(String key, String value) => _prefs.setString(key, value);

  String? getString(String key) => _prefs.getString(key);

  Future<bool> remove(String key) => _prefs.remove(key);
}
