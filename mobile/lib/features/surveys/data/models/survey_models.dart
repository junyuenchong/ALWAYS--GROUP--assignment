import '../../../../shared/models/pagination_models.dart';

/*
 * Survey API response models.
 * Parsed from GET /api/surveys, /api/surveys/{id}/questions, /api/outlets
 * and sent back on POST /api/survey-responses.
 */

// One row on the "Active Surveys" list
class SurveyListItem {
  final int id;
  final String title;
  final String? description;
  final int questionCount;

  SurveyListItem({
    required this.id,
    required this.title,
    this.description,
    required this.questionCount,
  });

  factory SurveyListItem.fromJson(Map<String, dynamic> json) => SurveyListItem(
        id: json['id'] as int,
        title: json['title'] as String,
        description: json['description'] as String?,
        questionCount: json['questionCount'] as int,
      );
}

// A, B, C, D choice shown under each question
class AnswerOption {
  final int id;
  final String optionKey;
  final String optionText;
  final int optionOrder;

  AnswerOption({
    required this.id,
    required this.optionKey,
    required this.optionText,
    required this.optionOrder,
  });

  factory AnswerOption.fromJson(Map<String, dynamic> json) => AnswerOption(
        id: json['id'] as int,
        optionKey: json['optionKey'] as String,
        optionText: json['optionText'] as String,
        optionOrder: json['optionOrder'] as int,
      );
}

class Question {
  final int id;
  final String questionText;
  final int questionOrder;
  final bool isRequired;
  final List<AnswerOption> options;

  Question({
    required this.id,
    required this.questionText,
    required this.questionOrder,
    required this.isRequired,
    required this.options,
  });

  factory Question.fromJson(Map<String, dynamic> json) => Question(
        id: json['id'] as int,
        questionText: json['questionText'] as String,
        questionOrder: json['questionOrder'] as int,
        isRequired: json['isRequired'] as bool,
        options: (json['options'] as List<dynamic>)
            .map((e) => AnswerOption.fromJson(e as Map<String, dynamic>))
            .toList(),
      );
}

/*
 * Wrapper for GET /api/surveys/{id}/questions.
 * totals come from backend — UI should not guess required count from loaded items.
 */
class SurveyQuestionsPage {
  final int surveyId;
  final String title;
  final int totalQuestions;
  final int totalRequiredQuestions;
  final CursorPage<Question> questions;

  SurveyQuestionsPage({
    required this.surveyId,
    required this.title,
    required this.totalQuestions,
    required this.totalRequiredQuestions,
    required this.questions,
  });

  factory SurveyQuestionsPage.fromJson(Map<String, dynamic> json) =>
      SurveyQuestionsPage(
        surveyId: json['surveyId'] as int,
        title: json['title'] as String,
        totalQuestions: json['totalQuestions'] as int,
        totalRequiredQuestions: json['totalRequiredQuestions'] as int,
        questions: CursorPage.fromJson(
          json['questions'] as Map<String, dynamic>,
          Question.fromJson,
        ),
      );
}

// Supermarket branch where the survey was conducted
class Outlet {
  final int id;
  final String code;
  final String name;
  final String city;

  Outlet({
    required this.id,
    required this.code,
    required this.name,
    required this.city,
  });

  factory Outlet.fromJson(Map<String, dynamic> json) => Outlet(
        id: json['id'] as int,
        code: json['code'] as String,
        name: json['name'] as String,
        city: json['city'] as String,
      );
}

/*
 * Customer info collected on the respondent screen.
 * toJson() is nested inside the survey submit payload.
 */
class RespondentFormData {
  String fullName;
  int? age;
  String? gender;
  String? email;
  String? phone;
  String? occupation;
  String? incomeRange;
  String? residenceArea;
  DateTime surveyDate;
  int outletId;

  RespondentFormData({
    this.fullName = '',
    this.age,
    this.gender,
    this.email,
    this.phone,
    this.occupation,
    this.incomeRange,
    this.residenceArea,
    DateTime? surveyDate,
    this.outletId = 0,
  }) : surveyDate = surveyDate ?? DateTime.now();

  Map<String, dynamic> toJson() => {
        'fullName': fullName,
        'age': age,
        'gender': gender,
        'email': email,
        'phone': phone,
        'occupation': occupation,
        'incomeRange': incomeRange,
        'residenceArea': residenceArea,
      };
}
