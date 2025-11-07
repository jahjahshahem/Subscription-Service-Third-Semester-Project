namespace API.DTOs.Constants;

/// <summary>
/// Provides a collection of predefined problem type URNs used to identify specific error conditions.
/// </summary>
public static class ProblemTypes {
    public const string InvalidArgument = "urn:subscriptions:problem:invalid-argument";
    public const string NotFound = "urn:subscriptions:problem:not-found";
    public const string AccessDenied = "urn:subscriptions:problem:access-denied";
    public const string InternalError = "urn:subscriptions:problem:internal-error";
}
