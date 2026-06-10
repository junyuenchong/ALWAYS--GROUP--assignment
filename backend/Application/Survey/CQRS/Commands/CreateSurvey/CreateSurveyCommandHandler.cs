using Application.Interfaces;
using Application.Survey.Models;
using Domain.Entities;
using MediatR;

namespace Application.Survey.CQRS.Commands.CreateSurvey;

/*
 * Persists a new survey aggregate (survey + questions + options).
 */
public class CreateSurveyCommandHandler(ISurveyRepository surveyRepository)
    : IRequestHandler<CreateSurveyCommand, CreateSurveyResult>
{
    public async Task<CreateSurveyResult> Handle(CreateSurveyCommand command, CancellationToken cancellationToken)
    {
        var survey = new Domain.Entities.Survey
        {
            Title = command.Input.Title,
            Description = command.Input.Description,
            IsActive = true,
            CreatedBy = command.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var q in command.Input.Questions.OrderBy(x => x.QuestionOrder))
        {
            var question = new Question
            {
                QuestionText = q.QuestionText,
                QuestionOrder = q.QuestionOrder,
                IsRequired = q.IsRequired,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var opt in q.Options.OrderBy(x => x.OptionOrder))
            {
                question.Options.Add(new Option
                {
                    OptionKey = opt.OptionKey,
                    OptionText = opt.OptionText,
                    OptionOrder = opt.OptionOrder
                });
            }

            survey.Questions.Add(question);
        }

        await surveyRepository.AddAsync(survey, cancellationToken);
        await surveyRepository.SaveChangesAsync(cancellationToken);

        return new CreateSurveyResult(survey.Id, survey.Title);
    }
}
