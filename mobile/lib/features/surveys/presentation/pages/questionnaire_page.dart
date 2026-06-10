import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../shared/widgets/cursor_list_view.dart';
import '../../data/models/survey_models.dart';
import '../providers/survey_providers.dart';

class QuestionnairePage extends ConsumerWidget {
  const QuestionnairePage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final surveyId = ModalRoute.of(context)!.settings.arguments as int;
    final data = ref.watch(surveyQuestionsProvider(surveyId));
    final questions = data.questions;
    final notifier = ref.read(surveyQuestionsProvider(surveyId).notifier);

    final answeredRequired = ref.watch(
      answerSelectionProvider.select(
        (answers) => questions.items
            .where((q) => q.isRequired && answers.containsKey(q.id))
            .length,
      ),
    );

    return Scaffold(
      appBar: AppBar(title: const Text('Questionnaire')),
      body: CursorListView<Question>(
        state: questions,
        onLoadMore: notifier.loadMore,
        onRefresh: notifier.refresh,
        onRetry: notifier.refresh,
        itemSpacing: 16,
        header: Container(
          width: double.infinity,
          color: Colors.green.shade50,
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(data.title, style: Theme.of(context).textTheme.titleMedium),
              const SizedBox(height: 4),
              Text(
                'Required answered: $answeredRequired / ${data.totalRequiredQuestions}'
                '  |  Loaded: ${questions.items.length} / ${data.totalQuestions}',
                style: Theme.of(context).textTheme.bodySmall,
              ),
            ],
          ),
        ),
        footer: Padding(
          padding: const EdgeInsets.all(16),
          child: FilledButton(
            onPressed: questions.items.isEmpty
                ? null
                : () => Navigator.pushNamed(context, '/review', arguments: surveyId),
            child: const Text('REVIEW ANSWERS'),
          ),
        ),
        itemBuilder: (context, question) => _QuestionCard(question: question),
      ),
    );
  }
}

/*
 * Isolated card — only rebuilds when this question's answer changes.
 */
class _QuestionCard extends ConsumerWidget {
  const _QuestionCard({required this.question});

  final Question question;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final selectedId = ref.watch(
      answerSelectionProvider.select((answers) => answers[question.id]),
    );

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Q${question.questionOrder}: ${question.questionText}',
              style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
            ),
            if (question.isRequired)
              Text(
                'Required',
                style: TextStyle(
                  color: selectedId == null ? Colors.red : Colors.grey,
                  fontSize: 12,
                ),
              ),
            const SizedBox(height: 8),
            ...question.options.map(
              (option) => RadioListTile<int>(
                title: Text('${option.optionKey}. ${option.optionText}'),
                value: option.id,
                groupValue: selectedId,
                onChanged: (value) {
                  ref.read(answerSelectionProvider.notifier).select(question.id, value!);
                },
              ),
            ),
          ],
        ),
      ),
    );
  }
}
