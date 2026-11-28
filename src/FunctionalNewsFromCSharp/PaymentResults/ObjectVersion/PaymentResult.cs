namespace FunctionalNewsFromCSharp.PaymentResults.ObjectVersion;

public class PaymentResultFirstVersion
{
    public bool Succcess { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
    public bool RequiresVerification { get; set; }
}

public enum PaymentStatus
{
    Succeded,
    Failed,
    RequiresVerification
}

public class PaymentResultEnumVersion
{
    public PaymentStatus Status { get; set; }
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
}
