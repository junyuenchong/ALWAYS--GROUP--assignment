namespace Api.Common;

/*
 * User-friendly error text — plain language, no stack traces or technical jargon.
 */
public static class ApiErrorMessages
{
    public const string Unexpected =
        "Something went wrong on our side. Please try again in a moment.";

    public const string InvalidCredentials =
        "Incorrect username or password. Please try again.";

    public const string SurveyNotFound =
        "This survey was not found or is no longer available.";

    public const string InvalidSubmission =
        "Your answers could not be saved. Please make sure every required question is answered.";

    public const string ReportNotFound =
        "No report was found for this survey. Try a different survey or date range.";

    public const string InvalidInput =
        "Please check your input and try again.";

    public const string NotFound =
        "The item you requested was not found.";

    public const string BadRequest =
        "We could not process your request. Please check the details and try again.";
}
