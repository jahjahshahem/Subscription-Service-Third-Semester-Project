namespace Common.DTOs; 

/// <summary>
/// Represents the various states a subscription can be in.
/// </summary>
/// <remarks>This enumeration is used to indicate the current status of a subscription, which can affect billing
/// and access rights.</remarks>
public enum SubscriptionStatus {
    Incomplete,
    IncompleteExpired,
    Trialing,
    Active,
    PastDue,
    Canceled,
    Unpaid,
    Paused,
}
