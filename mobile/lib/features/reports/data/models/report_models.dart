import '../../../../shared/models/pagination_models.dart';

/*
 * Report API models — parsed from GET /api/reports/survey-summary.
 * Used to draw bar charts and response counts on the reports screen.
 */

class SurveySummaryReport {
  final int surveyId;
  final String surveyTitle;
  final int totalResponses;
  final CursorPage<QuestionSummary> questions;

  SurveySummaryReport({
    required this.surveyId,
    required this.surveyTitle,
    required this.totalResponses,
    required this.questions,
  });

  factory SurveySummaryReport.fromJson(Map<String, dynamic> json) =>
      SurveySummaryReport(
        surveyId: json['surveyId'] as int,
        surveyTitle: json['surveyTitle'] as String,
        totalResponses: json['totalResponses'] as int,
        questions: CursorPage.fromJson(
          json['questions'] as Map<String, dynamic>,
          QuestionSummary.fromJson,
        ),
      );
}

// One question block inside the summary report
class QuestionSummary {
  final int questionId;
  final int questionOrder;
  final String questionText;
  final List<OptionSummary> options;

  QuestionSummary({
    required this.questionId,
    required this.questionOrder,
    required this.questionText,
    required this.options,
  });

  factory QuestionSummary.fromJson(Map<String, dynamic> json) => QuestionSummary(
        questionId: json['questionId'] as int,
        questionOrder: json['questionOrder'] as int,
        questionText: json['questionText'] as String,
        options: (json['options'] as List<dynamic>)
            .map((e) => OptionSummary.fromJson(e as Map<String, dynamic>))
            .toList(),
      );
}

// How many people picked each answer, and the percentage
class OptionSummary {
  final String optionKey;
  final String optionText;
  final int responseCount;
  final double percentage;

  OptionSummary({
    required this.optionKey,
    required this.optionText,
    required this.responseCount,
    required this.percentage,
  });

  factory OptionSummary.fromJson(Map<String, dynamic> json) => OptionSummary(
        optionKey: json['optionKey'] as String,
        optionText: json['optionText'] as String,
        responseCount: json['responseCount'] as int,
        percentage: (json['percentage'] as num).toDouble(),
      );
}
