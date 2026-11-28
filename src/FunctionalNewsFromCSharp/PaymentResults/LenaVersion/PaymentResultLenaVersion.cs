using Lena.Enumerations;

namespace FunctionalNewsFromCSharp.PaymentResults.LenaVersion;

public class PaymentResultLenaVersion
{
    public PaymentStatusLenaVersion Status { get; private set; } =  PaymentStatusLenaVersion.Succeeded;
    public string? ErrorMessage { get; private set; }
    
    protected PaymentResultLenaVersion()
    {}

    public void SetStatusSucceeded()
    {
        Status = PaymentStatusLenaVersion.Succeeded;
        ErrorMessage = null;
    }
    
    public void SetStatusFailed(string errorMessage)
    {
        Status = PaymentStatusLenaVersion.Failed;
        ErrorMessage = errorMessage;
    }
    
    public void SetStatusRequiresVerification(string errorMessage)
    {
        Status = PaymentStatusLenaVersion.RequiresVerification;
        ErrorMessage = errorMessage;
    }
}

public sealed class PaymentStatusLenaVersion(int id, string code, string name) : Enumeration(id, code, name)
{
    public static readonly PaymentStatusLenaVersion Succeeded =
        new(1, "SUCCESS", "Succeeded");

    public static readonly PaymentStatusLenaVersion Failed =
        new(2, "FAILED", "Failed");

    public static readonly PaymentStatusLenaVersion RequiresVerification =
        new(3, "VERIFY", "Requires verification");
}