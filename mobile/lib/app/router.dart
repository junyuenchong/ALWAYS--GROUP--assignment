import 'package:flutter/material.dart';
import '../features/auth/presentation/pages/login_page.dart';
import '../features/dashboard/presentation/pages/home_page.dart';
import '../features/dashboard/presentation/pages/splash_page.dart';
import '../features/reports/presentation/pages/reports_page.dart';
import '../features/surveys/presentation/pages/questionnaire_page.dart';
import '../features/surveys/presentation/pages/respondent_page.dart';
import '../features/surveys/presentation/pages/review_page.dart';
import '../features/surveys/presentation/pages/success_page.dart';
import '../features/surveys/presentation/pages/survey_list_page.dart';

class AppRouter {
  static const initialRoute = '/';

  static Map<String, WidgetBuilder> get routes => {
        '/': (context) => const SplashPage(),
        '/login': (context) => const LoginPage(),
        '/home': (context) => const HomePage(),
        '/surveys': (context) => const SurveyListPage(),
        '/respondent': (context) => const RespondentPage(),
        '/questions': (context) => const QuestionnairePage(),
        '/review': (context) => const ReviewPage(),
        '/success': (context) => const SuccessPage(),
        '/reports': (context) => const ReportsPage(),
      };
}
