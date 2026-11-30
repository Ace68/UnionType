namespace SearchPeople;

public static class SharedKernelWithUnion
{
    public record Attendee(string Name, string Email, string Company);
    public record Organizer(string Name, string Community);

    public union Person(SharedKernelWithUnion.Attendee, SharedKernelWithUnion.Organizer, string);
    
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