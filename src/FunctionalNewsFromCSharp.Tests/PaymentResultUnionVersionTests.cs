using FunctionalNewsFromCSharp.PaymentResults;
using FunctionalNewsFromCSharp.PaymentResults.UnionType;

namespace FunctionalNewsFromCSharp.Tests;

// I tipi PaymentSucceededUnionVersion / PaymentFailedUnionVersion /
// VerificationRequiredUnionVersion, la union PaymentResultUnionVersion e la
// classe EvaluatePaymentUnionResult vivono nel namespace
// FunctionalNewsFromCSharp.PaymentResults (vedi using in cima).
//

public class PaymentResultUnionVersionTests
{
    // ---- Process: scelta della variante corretta in base all'importo ----

    [Theory]
    [InlineData(0)]        // boundary: amount <= 0
    [InlineData(-1)]       // importo negativo
    [InlineData(-999.99)]
    public void Process_WithNonPositiveAmount_ReturnsVerificationRequired(decimal amount)
    {
        var result = EvaluatePaymentUnionResult.Process(amount);

        var verification = Assert.IsType<VerificationRequired>(result);
        Assert.Equal(new Uri("https://example.com/verify"), verification.VerificationUrl);
    }

    [Theory]
    [InlineData(1000.01)]  // boundary: primo valore > 1000
    [InlineData(5000)]
    public void Process_WithAmountOverThreshold_ReturnsPaymentFailed(decimal amount)
    {
        var result = EvaluatePaymentUnionResult.Process(amount);

        var failure = Assert.IsType<PaymentFailed>(result);
        Assert.Equal("Card declined!", failure.Reason);
    }

    [Theory]
    [InlineData(0.01)]     // boundary: primo valore > 0
    [InlineData(500)]
    [InlineData(1000)]     // boundary: 1000 NON e' > 1000, quindi successo
    public void Process_WithValidAmount_ReturnsPaymentSucceeded(decimal amount)
    {
        var result = EvaluatePaymentUnionResult.Process(amount);

        var success = Assert.IsType<PaymentSucceeded>(result);
        Assert.False(string.IsNullOrWhiteSpace(success.TransactionId));
        // ToString("N") produce 32 caratteri esadecimali senza trattini.
        Assert.True(Guid.TryParseExact(success.TransactionId, "N", out _));
    }

    [Fact]
    public void Process_WithTwoSuccessfulPayments_GeneratesDistinctTransactionIds()
    {
        var first = Assert.IsType<PaymentSucceeded>(EvaluatePaymentUnionResult.Process(100));
        var second = Assert.IsType<PaymentSucceeded>(EvaluatePaymentUnionResult.Process(100));

        Assert.NotEqual(first.TransactionId, second.TransactionId);
    }

    // ---- Describe: pattern matching esaustivo sulla union ----

    [Fact]
    public void Describe_PaymentSucceeded_ReturnsPaidMessage()
    {
        PaymentResult result = new PaymentSucceeded("abc123");

        Assert.Equal("Paid: abc123", EvaluatePaymentUnionResult.Describe(result));
    }

    [Fact]
    public void Describe_PaymentFailed_ReturnsFailedMessage()
    {
        PaymentResult result = new PaymentFailed("Card declined");

        Assert.Equal("Failed: Card declined", EvaluatePaymentUnionResult.Describe(result));
    }

    [Fact]
    public void Describe_VerificationRequired_ReturnsVerifyMessage()
    {
        PaymentResult result = new VerificationRequired(new Uri("https://example.org/verify"));

        Assert.Equal("Verify at: https://example.org/verify", EvaluatePaymentUnionResult.Describe(result));
    }

    [Fact]
    public void Process_And_Describe_ComposeConsistently()
    {
        // Process produce la variante, Describe la riconosce: percorso end-to-end.
        Assert.StartsWith("Verify at: ", EvaluatePaymentUnionResult.Describe(EvaluatePaymentUnionResult.Process(0)));
        Assert.StartsWith("Paid: ", EvaluatePaymentUnionResult.Describe(EvaluatePaymentUnionResult.Process(500)));
        Assert.StartsWith("Failed: ", EvaluatePaymentUnionResult.Describe(EvaluatePaymentUnionResult.Process(2000)));
    }

    // ---- Conversione implicita dal case type alla union ----

    [Fact]
    public void CaseType_ImplicitlyConvertsToUnion()
    {
        // Ogni case type e' assegnabile a una variabile di tipo union
        // senza cast esplicito (conversione implicita generata dalla union).
        PaymentResult succeeded = new PaymentSucceeded("tx");
        PaymentResult failed = new PaymentFailed("nope");
        PaymentResult verification = new VerificationRequired(new Uri("https://example.com/verify"));

        Assert.StartsWith("Paid: ", EvaluatePaymentUnionResult.Describe(succeeded));
        Assert.StartsWith("Failed: ", EvaluatePaymentUnionResult.Describe(failed));
        Assert.StartsWith("Verify at: ", EvaluatePaymentUnionResult.Describe(verification));
    }

    // ---- Caratteristiche dei record (uguaglianza strutturale) ----

    [Fact]
    public void Records_HaveStructuralEquality()
    {
        Assert.Equal(new PaymentSucceeded("tx"), new PaymentSucceeded("tx"));
        Assert.Equal(new PaymentFailed("reason"), new PaymentFailed("reason"));
        Assert.NotEqual(new PaymentFailed("a"), new PaymentFailed("b"));
    }
}
