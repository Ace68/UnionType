var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapPost("/payments/{scenario}", (string scenario) =>
{
    PaymentResult result = ProcessPayment(scenario);
    return result switch
    {
        PaymentSucceeded success => Results.Ok(new { success.TransactionId }),
        PaymentDeclined declined => Results.BadRequest(new { declined.Reason }),
        VerificationRequired verify => Results.Accepted(value: new { verify.RedirectUrl }),
        _ => throw new ArgumentOutOfRangeException()
    };
});

app.Run();

static PaymentResult ProcessPayment(string scenario) => scenario switch
{
    "ok" => new PaymentSucceeded(Guid.NewGuid()),
    "verify" => new VerificationRequired(new Uri("https://example.org/verification")),
    _ => new PaymentDeclined("Card declined")
};

public record PaymentSucceeded(Guid TransactionId);
public record PaymentDeclined(string Reason);
public record VerificationRequired(Uri RedirectUrl);
public union PaymentResult(PaymentSucceeded, PaymentDeclined, VerificationRequired);