import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../features/auth/presentation/providers/auth_providers.dart';
import '../features/surveys/presentation/providers/survey_providers.dart';

void performLogout(WidgetRef ref) {
  ref.read(answerSelectionProvider.notifier).clear();
  ref.read(respondentFormProvider.notifier).reset();
  ref.read(authProvider.notifier).logout();
}
