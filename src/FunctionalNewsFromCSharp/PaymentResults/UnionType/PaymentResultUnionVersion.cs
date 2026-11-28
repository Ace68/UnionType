namespace FunctionalNewsFromCSharp.PaymentResults.UnionType;

public record PaymentSucceeded(string TransactionId);
public record PaymentFailed(string Reason);
public record VerificationRequired(Uri VerificationUrl);
// public record PendingApproval(string TransactionIdl, string Message);

public union PaymentResult(
    PaymentSucceeded,
    PaymentFailed,
    VerificationRequired);

public static class EvaluatePaymentUnionResult
{
    /// <summary>
    /// Conversione implicita dal case type alla union
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public static PaymentResult Process(decimal amount)
    {
        if (amount <= 0)
            return new VerificationRequired(
                new Uri("https://example.com/verify"));

        if (amount > 1000)
            return new PaymentFailed("Card declined!");

        return new PaymentSucceeded(
            Guid.CreateVersion7().ToString("N"));
    }
    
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