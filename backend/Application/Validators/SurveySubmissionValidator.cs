namespace Application.Validators;

/*
 * Server-side rules for POST /api/survey-responses.
 * Mobile can skip validation, but backend must enforce data integrity.
 */
public static class SurveySubmissionValidator
{
    // Each answer must belong to the survey and match a real option for that question
    public static bool AreAnswersValid(
        IEnumerable<(int QuestionId, int OptionId)> submittedAnswers,
        ILookup<int, int> allowedOptionsByQuestionId)
    {
        foreach (var (questionId, optionId) in submittedAnswers)
        {
            if (!allowedOptionsByQuestionId[questionId].Contains(optionId))
                return false;
        }

        return true;
    }

    // Every required question must have an answer in the payload
    public static bool AreAllRequiredAnswered(
        IEnumerable<int> requiredQuestionIds,
        IEnumerable<int> answeredQuestionIds)
    {
        var answeredSet = answeredQuestionIds.ToHashSet();
        return !requiredQuestionIds.Any(id => !answeredSet.Contains(id));
    }
}
