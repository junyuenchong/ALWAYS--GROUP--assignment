using Application.Interfaces;
using Application.Survey.Models;
using Application.Validators;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Survey.CQRS.Commands.SubmitSurveyResponse;

/*
 * Validates and saves a completed survey response from the mobile app.
 * Returns null when survey is invalid or answers fail business rules.
 */
public class SubmitSurveyResponseCommandHandler(IApplicationDbContext db)
    : IRequestHandler<SubmitSurveyResponseCommand, SubmitSurveyResult?>
{
    public async Task<SubmitSurveyResult?> Handle(
        SubmitSurveyResponseCommand command, CancellationToken cancellationToken)
    {
        var input = command.Input;

        var surveyExists = await db.Surveys.AsNoTracking()
            .AnyAsync(s => s.Id == input.SurveyId && s.IsActive, cancellationToken);
        if (!surveyExists) return null;

        // Build lookup of valid option ids per question for this survey
        var allowedAnswers = await db.Options.AsNoTracking()
            .Where(o => o.Question.SurveyId == input.SurveyId)
            .Select(o => new { o.QuestionId, o.Id })
            .ToListAsync(cancellationToken);

        var allowedLookup = allowedAnswers.ToLookup(x => x.QuestionId, x => x.Id);
        var submitted = input.Answers.Select(a => (a.QuestionId, a.AnswerOptionId));

        if (!SurveySubmissionValidator.AreAnswersValid(submitted, allowedLookup))
            return null;

        var requiredIds = await db.Questions.AsNoTracking()
            .Where(q => q.SurveyId == input.SurveyId && q.IsRequired)
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);

        var answeredIds = input.Answers.Select(a => a.QuestionId);
        if (!SurveySubmissionValidator.AreAllRequiredAnswered(requiredIds, answeredIds))
            return null;

        var respondent = new Respondent
        {
            FullName = input.Respondent.FullName,
            Age = input.Respondent.Age,
            Gender = input.Respondent.Gender,
            Email = input.Respondent.Email,
            Phone = input.Respondent.Phone,
            Occupation = input.Respondent.Occupation,
            IncomeRange = input.Respondent.IncomeRange,
            ResidenceArea = input.Respondent.ResidenceArea,
            CreatedAt = DateTime.UtcNow
        };

        var response = new SurveyResponse
        {
            SurveyId = input.SurveyId,
            Respondent = respondent,
            MerchandiserId = input.MerchandiserId,
            OutletId = input.OutletId,
            SurveyDate = input.SurveyDate,
            Notes = input.Notes,
            CreatedAt = DateTime.UtcNow,
            ResponseAnswers = input.Answers.Select(a => new ResponseAnswer
            {
                QuestionId = a.QuestionId,
                OptionId = a.AnswerOptionId,
                CreatedAt = DateTime.UtcNow
            }).ToList()
        };

        db.SurveyResponses.Add(response);
        await db.SaveChangesAsync(cancellationToken);
        return new SubmitSurveyResult(response.Id, "Survey response submitted successfully.");
    }
}
