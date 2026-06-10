using Application.Survey.Models;
using MediatR;

namespace Application.Survey.CQRS.Commands.CreateSurvey;

/* Admin/setup — create survey with nested questions and options */
public record CreateSurveyCommand(CreateSurveyInput Input, int? CreatedBy) : IRequest<CreateSurveyResult>;
