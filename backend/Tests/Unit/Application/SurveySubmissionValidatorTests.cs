using Application.Validators;
using Xunit;

namespace Tests.Unit.Application;

/*
 * Unit tests for submit-survey validation rules (required questions, valid options).
 */
[Trait("Category", "Unit")]
public class SurveySubmissionValidatorTests
{
    [Fact]
    public void AreAllRequiredAnswered_ReturnsFalse_WhenRequiredMissing()
    {
        var required = new[] { 1, 2, 3 };
        var answered = new[] { 1, 2 };

        var result = SurveySubmissionValidator.AreAllRequiredAnswered(required, answered);

        Assert.False(result);
    }

    [Fact]
    public void AreAnswersValid_ReturnsFalse_WhenOptionNotAllowed()
    {
        var submitted = new[] { (QuestionId: 1, OptionId: 99) };
        var allowed = new[] { (QuestionId: 1, Id: 1), (QuestionId: 1, Id: 2) }
            .ToLookup(x => x.QuestionId, x => x.Id);

        var result = SurveySubmissionValidator.AreAnswersValid(submitted, allowed);

        Assert.False(result);
    }
}
