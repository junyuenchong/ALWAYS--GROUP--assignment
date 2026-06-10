using Api.DTOs.Survey.Projections;
using Api.DTOs.Survey.Requests;
using Api.DTOs.Survey.Responses;
using Api.Mappings.Common;
using Application.Survey.CQRS.Commands.CreateSurvey;
using Application.Survey.CQRS.Commands.SubmitSurveyResponse;
using Application.Survey.Models;

namespace Api.Mappings.Survey;

/*
 * Survey feature mappings — requests, responses, and read-model projections.
 * Controllers call ToCommand() / ToDto() / ToProjection() extension methods.
 */
public static class SurveyMappings
{
    public static CreateSurveyCommand ToCommand(this CreateSurveyRequest dto, int? createdBy) =>
        new(dto.ToInput(), createdBy);

    public static CreateSurveyInput ToInput(this CreateSurveyRequest dto) =>
        new(dto.Title, dto.Description, dto.Questions.Select(q => new CreateQuestionInput(
            q.QuestionText, q.QuestionOrder, q.IsRequired,
            q.Options.Select(o => new CreateOptionInput(o.OptionKey, o.OptionText, o.OptionOrder)).ToList())).ToList());

    public static CreateSurveyResponse ToDto(this CreateSurveyResult result) =>
        new(result.Id, result.Title);

    public static SubmitSurveyResponseCommand ToCommand(this SubmitSurveyResponseRequest dto) =>
        new(dto.ToInput());

    // Flatten nested respondent + answers into Application input model
    public static SubmitSurveyInput ToInput(this SubmitSurveyResponseRequest dto) =>
        new(dto.SurveyId, dto.MerchandiserId, dto.OutletId, dto.SurveyDate, dto.Notes,
            new RespondentInput(dto.Respondent.FullName, dto.Respondent.Age, dto.Respondent.Gender,
                dto.Respondent.Email, dto.Respondent.Phone, dto.Respondent.Occupation,
                dto.Respondent.IncomeRange, dto.Respondent.ResidenceArea),
            dto.Answers.Select(a => new AnswerSubmissionInput(a.QuestionId, a.AnswerOptionId)).ToList());

    public static SubmitSurveyResponseResponse ToDto(this SubmitSurveyResult result) =>
        new(result.ResponseId, result.Message);

    public static ActiveSurveyResponse ToProjection(this ActiveSurveyResult r) =>
        new(r.Id, r.Title, r.Description, r.QuestionCount);

    public static OutletResponse ToProjection(this OutletResult r) =>
        new(r.Id, r.Code, r.Name, r.City);

    // Questions page includes cursor metadata for mobile infinite scroll
    public static SurveyQuestionsResponse ToProjection(this SurveyQuestionsResult r) =>
        new(r.SurveyId, r.Title, r.TotalQuestions, r.TotalRequiredQuestions,
            r.Questions.ToDto(q => new QuestionResponse(q.Id, q.QuestionText, q.QuestionOrder, q.IsRequired,
                q.Options.Select(o => new OptionResponse(o.Id, o.OptionKey, o.OptionText, o.OptionOrder)).ToList())));
}
