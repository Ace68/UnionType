using FunctionalNewsFromCSharp.PaymentResults.ObjectVersion;

namespace FunctionalNewsFromCSharp.Tests;

public class PaymentResultTest
{
    [Fact]
    public void Can_Validate_Any_Payment_Status()
    {
        var successResult = new PaymentResultFirstVersion
        {
            Succcess = true,
            ErrorMessage = "Card declined"
        };
        Assert.NotNull(successResult);
        
        var failureResult = new PaymentResultFirstVersion
        {
            Succcess = false,
            TransactionId = "ABC123"
        };
        Assert.NotNull(failureResult);
        
        var requiresVerificationResult = new PaymentResultFirstVersion
        {
            Succcess = true,
            RequiresVerification = true
        };
        Assert.NotNull(requiresVerificationResult);
    }

    [Fact]
    public void Can_Enum_Solve_The_Problem()
    {
        var paymentSucceded = new PaymentResultEnumVersion
        {
            Status = PaymentStatus.Succeded,
            ErrorMessage = "Card declined"
        };
        Assert.NotNull(paymentSucceded);
        
        var paymentFailed = new PaymentResultEnumVersion
        {
            Status = PaymentStatus.Failed,
            TransactionId = "ABC123"
        };
        Assert.NotNull(paymentFailed);
        
        var paymentRequiresValidation = new PaymentResultEnumVersion
        {
            Status = PaymentStatus.RequiresVerification,
            TransactionId = "ABC123"
        };
        Assert.NotNull(paymentRequiresValidation);        
    }
}