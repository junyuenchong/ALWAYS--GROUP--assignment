import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../core/errors/api_exception.dart';
import '../../../../core/errors/error_messages.dart';
import '../../../auth/presentation/providers/auth_providers.dart';
import '../../data/survey_repository.dart';
import '../providers/survey_providers.dart';

class ReviewPage extends ConsumerStatefulWidget {
  const ReviewPage({super.key});

  @override
  ConsumerState<ReviewPage> createState() => _ReviewPageState();
}

class _ReviewPageState extends ConsumerState<ReviewPage> {
  final _notesController = TextEditingController();
  bool _submitting = false;

  @override
  void dispose() {
    _notesController.dispose();
    super.dispose();
  }

  void _showError(String message) {
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(content: Text(message)),
    );
  }

  Future<void> _submit(int surveyId) async {
    setState(() => _submitting = true);

    try {
      final auth = ref.read(authProvider).user!;
      final respondent = ref.read(respondentFormProvider);
      final answers = ref.read(answerSelectionProvider);

      final responseId = await ref.read(surveyRepositoryProvider).submitSurveyResponse(
            surveyId: surveyId,
            merchandiserId: auth.merchandiserId,
            outletId: respondent.outletId,
            surveyDate: respondent.surveyDate,
            respondent: respondent,
            answers: answers,
            notes: _notesController.text.trim().isEmpty
                ? null
                : _notesController.text.trim(),
          );

      if (mounted) {
        Navigator.pushReplacementNamed(
          context,
          '/success',
          arguments: responseId,
        );
      }
    } on ApiException catch (e) {
      if (mounted) _showError(e.message);
    } catch (e) {
      if (mounted) _showError(ErrorMessages.from(e));
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final surveyId = ModalRoute.of(context)!.settings.arguments as int;
    final respondent = ref.watch(respondentFormProvider);
    final answers = ref.watch(answerSelectionProvider);
    final data = ref.watch(surveyQuestionsProvider(surveyId));
    final questions = data.questions;

    if (questions.isLoading) {
      return Scaffold(
        appBar: AppBar(title: const Text('Review & Submit')),
        body: const Center(child: CircularProgressIndicator()),
      );
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Review & Submit')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Card(
            child: ListTile(
              title: const Text('Respondent'),
              subtitle: Text(
                '${respondent.fullName}'
                '${respondent.age != null ? ', Age ${respondent.age}' : ''}',
              ),
            ),
          ),
          const SizedBox(height: 8),
          ...questions.items.map((q) {
            final optionId = answers[q.id];
            final option = q.options.firstWhere((o) => o.id == optionId);
            return Card(
              child: ListTile(
                title: Text('Q${q.questionOrder}: ${q.questionText}'),
                subtitle: Text('${option.optionKey}. ${option.optionText}'),
              ),
            );
          }),
          const SizedBox(height: 8),
          TextField(
            controller: _notesController,
            decoration: const InputDecoration(
              labelText: 'Notes (optional)',
              border: OutlineInputBorder(),
            ),
            maxLines: 2,
          ),
          const SizedBox(height: 16),
          FilledButton(
            onPressed: _submitting ? null : () => _submit(surveyId),
            child: _submitting
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2),
                  )
                : const Text('SUBMIT SURVEY'),
          ),
        ],
      ),
    );
  }
}
