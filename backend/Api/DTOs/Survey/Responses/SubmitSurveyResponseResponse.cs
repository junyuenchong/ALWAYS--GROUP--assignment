namespace Api.DTOs.Survey.Responses;

/* Confirms saved survey response — ResponseId shown on mobile success screen */
public record SubmitSurveyResponseResponse(int ResponseId, string Message);
