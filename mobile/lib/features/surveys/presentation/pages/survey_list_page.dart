import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../shared/widgets/cursor_list_view.dart';
import '../../../auth/presentation/providers/auth_providers.dart';
import '../providers/survey_providers.dart';

class SurveyListPage extends ConsumerWidget {
  const SurveyListPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state = ref.watch(surveyListProvider);
    final auth = ref.watch(authProvider).user;
    if (auth == null) {
      return const Scaffold(
        body: Center(child: CircularProgressIndicator()),
      );
    }

    final notifier = ref.read(surveyListProvider.notifier);

    return Scaffold(
      appBar: AppBar(title: const Text('Active Surveys')),
      body: CursorListView(
        state: state,
        emptyMessage: 'No active surveys available.',
        onLoadMore: notifier.loadMore,
        onRefresh: notifier.refresh,
        onRetry: notifier.loadInitial,
        itemSpacing: 12,
        itemBuilder: (context, survey) => Card(
          child: ListTile(
            leading: const CircleAvatar(child: Icon(Icons.assignment)),
            title: Text(survey.title),
            subtitle: Text(
              '${survey.questionCount} questions'
              '${survey.description != null ? '\n${survey.description}' : ''}',
            ),
            isThreeLine: survey.description != null,
            trailing: const Icon(Icons.chevron_right),
            onTap: () {
              ref.read(respondentFormProvider.notifier).reset(
                    defaultOutletId: auth.assignedOutletId,
                  );
              ref.read(answerSelectionProvider.notifier).clear();
              Navigator.pushNamed(context, '/respondent', arguments: survey.id);
            },
          ),
        ),
      ),
    );
  }
}
