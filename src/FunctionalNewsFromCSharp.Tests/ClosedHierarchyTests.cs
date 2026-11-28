using FunctionalNewsFromCSharp.PaymentResults.HierarchyClosed;

namespace FunctionalNewsFromCSharp.Tests;

// I tipi PaymentResult / PaymentSucceeded / PaymentFailed / VerificationRequired
// e la classe EvaluatePaymentResult sono dichiarati nel namespace globale
// (il file PaymentResultClosedHierarchyVersion.cs non ha namespace),
// quindi sono raggiungibili direttamente grazie alla ProjectReference.
public class ClosedHierarchyTests
{
    // ---- Process: scelta della variante corretta in base all'importo ----

    [Theory]
    [InlineData(0)]      // boundary: amount <= 0
    [InlineData(-1)]     // importo negativo
    [InlineData(-999.99)]
    public void Process_WithNonPositiveAmount_ReturnsPaymentFailed(decimal amount)
    {
        var result = EvaluatePaymentHierarchyResult.Process(amount);

        var failure = Assert.IsType<PaymentFailed>(result);
        Assert.Equal("Invalid amount", failure.Reason);
    }

    [Theory]
    [InlineData(1000.01)] // boundary: primo valore > 1000
    [InlineData(5000)]
    public void Process_WithAmountOverThreshold_ReturnsVerificationRequired(decimal amount)
    {
        var result = EvaluatePaymentHierarchyResult.Process(amount);

        var verification = Assert.IsType<VerificationRequired>(result);
        Assert.Equal(new Uri("https://example.com/verify"), verification.VerificationUrl);
    }

    [Theory]
    [InlineData(0.01)]   // boundary: primo valore > 0
    [InlineData(500)]
    [InlineData(1000)]   // boundary: 1000 NON e' > 1000, quindi successo
    public void Process_WithValidAmount_ReturnsPaymentSucceeded(decimal amount)
    {
        var result = EvaluatePaymentHierarchyResult.Process(amount);

        var success = Assert.IsType<PaymentSucceeded>(result);
        Assert.False(string.IsNullOrWhiteSpace(success.TransactionId));
        // ToString("N") produce 32 caratteri esadecimali senza trattini.
        Assert.True(Guid.TryParseExact(success.TransactionId, "N", out _));
    }

    [Fact]
    public void Process_WithTwoSuccessfulPayments_GeneratesDistinctTransactionIds()
    {
        var first = Assert.IsType<PaymentSucceeded>(EvaluatePaymentHierarchyResult.Process(100));
        var second = Assert.IsType<PaymentSucceeded>(EvaluatePaymentHierarchyResult.Process(100));

        Assert.NotEqual(first.TransactionId, second.TransactionId);
    }

    [Fact]
    public void Describe_PaymentSucceeded_ReturnsPaidMessage()
    {
        var result = new PaymentSucceeded("abc123");

        Assert.Equal("Paid: abc123", EvaluatePaymentHierarchyResult.Describe(result));
    }

    [Fact]
    public void Describe_PaymentFailed_ReturnsFailedMessage()
    {
        var result = new PaymentFailed("Card declined");

        Assert.Equal("Failed: Card declined", EvaluatePaymentHierarchyResult.Describe(result));
    }

    [Fact]
    public void Describe_VerificationRequired_ReturnsVerifyMessage()
    {
        var result = new VerificationRequired(new Uri("https://example.org/verify"));

        Assert.Equal("Verify at: https://example.org/verify", EvaluatePaymentHierarchyResult.Describe(result));
    }

    [Fact]
    public void Process_And_Describe_ComposeConsistently()
    {
        // Process produce la variante, Describe la riconosce: percorso end-to-end.
        Assert.StartsWith("Failed: ", EvaluatePaymentHierarchyResult.Describe(EvaluatePaymentHierarchyResult.Process(0)));
        Assert.StartsWith("Paid: ", EvaluatePaymentHierarchyResult.Describe(EvaluatePaymentHierarchyResult.Process(500)));
        Assert.StartsWith("Verify at: ", EvaluatePaymentHierarchyResult.Describe(EvaluatePaymentHierarchyResult.Process(2000)));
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
