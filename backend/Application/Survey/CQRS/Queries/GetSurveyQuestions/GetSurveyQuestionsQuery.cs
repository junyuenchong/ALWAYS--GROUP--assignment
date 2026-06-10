using Application.Common;
using Application.Survey.Models;
using MediatR;

namespace Application.Survey.CQRS.Queries.GetSurveyQuestions;

/* One survey's questions + options — paginated for long forms */
public record GetSurveyQuestionsQuery(int SurveyId, CursorPageRequest Page)
    : IRequest<SurveyQuestionsResult?>;
