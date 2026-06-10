namespace Api.Common;

/*
 * Standard API error JSON — always { "error": "friendly message" }.
 * Mobile reads the "error" field to show messages to merchandisers.
 */
public record ApiErrorResponse(string Error);
