import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../core/errors/error_messages.dart';
import '../../../../shared/widgets/cursor_page_states.dart';
import '../../../../shared/widgets/cursor_list_view.dart';
import '../../../surveys/presentation/providers/survey_providers.dart';
import '../../data/models/report_models.dart';
import '../providers/report_providers.dart';

class ReportsPage extends ConsumerWidget {
  const ReportsPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final surveyState = ref.watch(surveyListProvider);
    final surveyNotifier = ref.read(surveyListProvider.notifier);

    return Scaffold(
      appBar: AppBar(title: const Text('Survey Reports')),
      body: CursorListView(
        state: surveyState,
        emptyMessage: 'No surveys available.',
        onLoadMore: surveyNotifier.loadMore,
        onRefresh: surveyNotifier.refresh,
        onRetry: surveyNotifier.loadInitial,
        itemSpacing: 12,
        itemBuilder: (context, survey) => _SurveyReportCard(surveyId: survey.id, title: survey.title),
      ),
    );
  }
}

/*
 * Lazy report card — API is called only after the user expands it.
 */
class _SurveyReportCard extends ConsumerStatefulWidget {
  const _SurveyReportCard({
    required this.surveyId,
    required this.title,
  });

  final int surveyId;
  final String title;

  @override
  ConsumerState<_SurveyReportCard> createState() => _SurveyReportCardState();
}

class _SurveyReportCardState extends ConsumerState<_SurveyReportCard> {
  bool _expanded = false;

  @override
  Widget build(BuildContext context) {
    final reportState = ref.watch(reportSummaryProvider(widget.surveyId));
    final notifier = ref.read(reportSummaryProvider(widget.surveyId).notifier);

    return Card(
      child: ExpansionTile(
        title: Text(widget.title),
        subtitle: _expanded && reportState.hasLoaded
            ? Text('Total responses: ${reportState.totalResponses}')
            : const Text('Tap to load report'),
        onExpansionChanged: (expanded) {
          setState(() => _expanded = expanded);
          if (expanded) notifier.loadInitial();
        },
        children: [
          if (reportState.questions.isLoading)
            const Padding(
              padding: EdgeInsets.all(24),
              child: Center(child: CircularProgressIndicator(strokeWidth: 2)),
            )
          else if (reportState.questions.error != null)
            CursorPageError(
              message: ErrorMessages.from(reportState.questions.error),
              onRetry: notifier.loadInitial,
            )
          else
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
              child: Column(
                children: [
                  ...reportState.questions.items.map((q) => _QuestionSummaryBlock(
                        question: q,
                        totalResponses: reportState.totalResponses,
                      )),
                  if (reportState.questions.hasMore)
                    TextButton.icon(
                      onPressed: reportState.questions.isLoadingMore
                          ? null
                          : notifier.loadMore,
                      icon: reportState.questions.isLoadingMore
                          ? const SizedBox(
                              width: 16,
                              height: 16,
                              child: CircularProgressIndicator(strokeWidth: 2),
                            )
                          : const Icon(Icons.expand_more),
                      label: const Text('Load more questions'),
                    ),
                ],
              ),
            ),
        ],
      ),
    );
  }
}

class _QuestionSummaryBlock extends StatelessWidget {
  const _QuestionSummaryBlock({
    required this.question,
    required this.totalResponses,
  });

  final QuestionSummary question;
  final int totalResponses;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            'Q${question.questionOrder}: ${question.questionText}',
            style: const TextStyle(fontWeight: FontWeight.w600),
          ),
          const SizedBox(height: 8),
          ...question.options.map((o) => Padding(
                padding: const EdgeInsets.only(bottom: 6),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      '${o.optionKey}. ${o.optionText} — '
                      '${o.responseCount} (${o.percentage}%)',
                    ),
                    LinearProgressIndicator(
                      value: totalResponses > 0 ? o.percentage / 100 : 0,
                      minHeight: 6,
                      borderRadius: BorderRadius.circular(4),
                    ),
                  ],
                ),
              )),
        ],
      ),
    );
  }
}
