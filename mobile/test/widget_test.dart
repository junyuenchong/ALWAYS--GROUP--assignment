import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:survey_system/app/app.dart';
import 'package:survey_system/core/storage/shared_prefs.dart';

void main() {
  TestWidgetsFlutterBinding.ensureInitialized();

  setUp(() {
    SharedPreferences.setMockInitialValues({});
  });

  testWidgets('App launches login screen', (WidgetTester tester) async {
    final sharedPrefs = await SharedPrefs.create();
    await tester.pumpWidget(
      ProviderScope(
        overrides: [sharedPrefsProvider.overrideWithValue(sharedPrefs)],
        child: const SurveyApp(),
      ),
    );
    await tester.pumpAndSettle();

    expect(find.text('Merchandiser Login'), findsOneWidget);
  });
}
