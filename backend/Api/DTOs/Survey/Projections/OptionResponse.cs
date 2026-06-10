namespace Api.DTOs.Survey.Projections;

/* One multiple-choice option (A, B, C, D) under a question */
public record OptionResponse(int Id, string OptionKey, string OptionText, int OptionOrder);
