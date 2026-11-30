namespace SearchPeople;

public static class SharedKernelWithInterface
{
    public record Attendee(string Name, string Email, string Company) : IPerson;
    public record Organizer(string Name, string Community) : IPerson;

    public interface IPerson { string Name { get; } }
    
    public static readonly List<Attendee> Attendees =
    [
        new("Alberto Acerbis", "alberto.acerbis@gmail.com", "Intre"),
        new("Alberto Mori", "am@compnay.com", "CodicePlastico")
    ];

    public static readonly List<Organizer> Organizers =
    [
        new("Andrea Saltarello", "Improove"),
        new("Lorenzo Barbieri", "One man show")
    ];
}