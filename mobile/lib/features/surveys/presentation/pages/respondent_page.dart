import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../core/errors/error_messages.dart';
import '../../../../shared/widgets/cursor_page_states.dart';
import '../../data/models/survey_models.dart';
import '../providers/survey_providers.dart';

class RespondentPage extends ConsumerStatefulWidget {
  const RespondentPage({super.key});

  @override
  ConsumerState<RespondentPage> createState() => _RespondentPageState();
}

class _RespondentPageState extends ConsumerState<RespondentPage> {
  final _formKey = GlobalKey<FormState>();
  late final TextEditingController _nameController;
  late final TextEditingController _ageController;
  late final TextEditingController _phoneController;
  late final TextEditingController _emailController;
  late final TextEditingController _occupationController;
  late final TextEditingController _residenceController;

  static const _genders = ['Male', 'Female', 'Other', 'Prefer not to say'];
  static const _incomeRanges = [
    'Below 3000',
    '3000 - 5000',
    '5000 - 8000',
    '8000 - 12000',
    'Above 12000',
  ];

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController();
    _ageController = TextEditingController();
    _phoneController = TextEditingController();
    _emailController = TextEditingController();
    _occupationController = TextEditingController();
    _residenceController = TextEditingController();
  }

  @override
  void dispose() {
    _nameController.dispose();
    _ageController.dispose();
    _phoneController.dispose();
    _emailController.dispose();
    _occupationController.dispose();
    _residenceController.dispose();
    super.dispose();
  }

  void _next(int surveyId) {
    if (!_formKey.currentState!.validate()) return;

    final outletId = ref.read(respondentFormProvider).outletId;

    ref.read(respondentFormProvider.notifier).update(RespondentFormData(
          fullName: _nameController.text.trim(),
          age: int.tryParse(_ageController.text),
          gender: ref.read(respondentFormProvider).gender,
          email: _emailController.text.trim().isEmpty
              ? null
              : _emailController.text.trim(),
          phone: _phoneController.text.trim().isEmpty
              ? null
              : _phoneController.text.trim(),
          occupation: _occupationController.text.trim().isEmpty
              ? null
              : _occupationController.text.trim(),
          incomeRange: ref.read(respondentFormProvider).incomeRange,
          residenceArea: _residenceController.text.trim().isEmpty
              ? null
              : _residenceController.text.trim(),
          surveyDate: ref.read(respondentFormProvider).surveyDate,
          outletId: outletId,
        ));

    Navigator.pushNamed(context, '/questions', arguments: surveyId);
  }

  void _syncControllers(RespondentFormData form) {
    if (_nameController.text.isEmpty && form.fullName.isNotEmpty) {
      _nameController.text = form.fullName;
    }
  }

  @override
  Widget build(BuildContext context) {
    final surveyId = ModalRoute.of(context)!.settings.arguments as int;
    final form = ref.watch(respondentFormProvider);
    final outletState = ref.watch(outletsProvider);
    _syncControllers(form);

    return Scaffold(
      appBar: AppBar(title: const Text('Respondent Details')),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            TextFormField(
              controller: _nameController,
              decoration: const InputDecoration(
                labelText: 'Full Name *',
                border: OutlineInputBorder(),
              ),
              validator: (v) =>
                  v == null || v.trim().isEmpty ? 'Required' : null,
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _ageController,
              keyboardType: TextInputType.number,
              decoration: const InputDecoration(
                labelText: 'Age',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 12),
            DropdownButtonFormField<String>(
              value: form.gender,
              decoration: const InputDecoration(
                labelText: 'Gender',
                border: OutlineInputBorder(),
              ),
              items: _genders
                  .map((g) => DropdownMenuItem(value: g, child: Text(g)))
                  .toList(),
              onChanged: (v) {
                ref.read(respondentFormProvider.notifier).update(
                      RespondentFormData(
                        fullName: form.fullName,
                        age: form.age,
                        gender: v,
                        email: form.email,
                        phone: form.phone,
                        occupation: form.occupation,
                        incomeRange: form.incomeRange,
                        residenceArea: form.residenceArea,
                        surveyDate: form.surveyDate,
                        outletId: form.outletId,
                      ),
                    );
              },
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _occupationController,
              decoration: const InputDecoration(
                labelText: 'Occupation',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 12),
            DropdownButtonFormField<String>(
              value: form.incomeRange,
              decoration: const InputDecoration(
                labelText: 'Income Range',
                border: OutlineInputBorder(),
              ),
              items: _incomeRanges
                  .map((r) => DropdownMenuItem(value: r, child: Text(r)))
                  .toList(),
              onChanged: (v) {
                ref.read(respondentFormProvider.notifier).update(
                      RespondentFormData(
                        fullName: form.fullName,
                        age: form.age,
                        gender: form.gender,
                        email: form.email,
                        phone: form.phone,
                        occupation: form.occupation,
                        incomeRange: v,
                        residenceArea: form.residenceArea,
                        surveyDate: form.surveyDate,
                        outletId: form.outletId,
                      ),
                    );
              },
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _residenceController,
              decoration: const InputDecoration(
                labelText: 'Residence Area',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 12),
            TextFormField(
              controller: _phoneController,
              keyboardType: TextInputType.phone,
              decoration: const InputDecoration(
                labelText: 'Phone',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 12),
            if (outletState.isLoading)
              const LinearProgressIndicator()
            else if (outletState.error != null)
              CursorPageError(
                message: ErrorMessages.from(outletState.error),
                onRetry: () => ref.read(outletsProvider.notifier).loadInitial(),
              )
            else
              DropdownButtonFormField<int>(
                value: form.outletId == 0 ? null : form.outletId,
                decoration: const InputDecoration(
                  labelText: 'Survey Outlet *',
                  border: OutlineInputBorder(),
                ),
                items: outletState.items
                    .map((o) => DropdownMenuItem(
                          value: o.id,
                          child: Text('${o.name} (${o.city})'),
                        ))
                    .toList(),
                onChanged: (v) {
                  if (v != null) {
                    ref.read(respondentFormProvider.notifier).setOutletId(v);
                  }
                },
                validator: (v) => v == null ? 'Select an outlet' : null,
              ),
            if (outletState.hasMore)
              TextButton(
                onPressed: outletState.isLoadingMore
                    ? null
                    : () => ref.read(outletsProvider.notifier).loadMore(),
                child: outletState.isLoadingMore
                    ? const SizedBox(
                        height: 16,
                        width: 16,
                        child: CircularProgressIndicator(strokeWidth: 2),
                      )
                    : const Text('Load more outlets from server'),
              ),
            const SizedBox(height: 24),
            FilledButton(
              onPressed: () => _next(surveyId),
              child: const Text('NEXT: Questions'),
            ),
          ],
        ),
      ),
    );
  }
}
