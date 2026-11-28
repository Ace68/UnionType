namespace FunctionalNewsFromCSharp.PaymentResults.HierarchyClosed;

public closed record class PaymentResult;

public record PaymentSucceeded(
    string TransactionId) : PaymentResult;

public record PaymentFailed(
    string Reason) : PaymentResult;

public record VerificationRequired(
    Uri VerificationUrl) : PaymentResult;

// public sealed record PaymentPending(
//     string RequestId) : PaymentResult;


public static class EvaluatePaymentHierarchyResult
{
    public static PaymentResult Process(decimal amount)
    {
        if (amount <= 0)
            return new VerificationRequired(
                new Uri("https://example.com/verify"));

        if (amount > 1000)
            return new PaymentFailed(
                "Invalid amount");

        return new PaymentSucceeded(
            Guid.CreateVersion7().ToString("N"));
    }
    
    /// <summary>
    /// Poiché PaymentResult è closed e tutte le alternative sono gestite,
    /// il compilatore considera lo switch esaustivo.
    /// </summary>
    public static string Describe(PaymentResult result) =>
        result switch
        {
            PaymentSucceeded success =>
                $"Paid: {success.TransactionId}",

            PaymentFailed failure =>
                $"Failed: {failure.Reason}",

            VerificationRequired verification =>
                $"Verify at: {verification.VerificationUrl}"
        };
}