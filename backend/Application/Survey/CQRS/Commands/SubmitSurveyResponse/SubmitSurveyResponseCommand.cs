using Application.Survey.Models;
using MediatR;

namespace Application.Survey.CQRS.Commands.SubmitSurveyResponse;

/* Mobile final submit — respondent + answers for one survey */
public record SubmitSurveyResponseCommand(SubmitSurveyInput Input) : IRequest<SubmitSurveyResult?>;
