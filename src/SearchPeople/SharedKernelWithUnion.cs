namespace SearchPeople;

public static class SharedKernelWithUnion
{
    public record Attendee(string Name, string Email, string Company);
    public record Organizer(string Name, string Community);

    public union Person(Attendee, Organizer, string);
    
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
    
    // public union Person(Attendee, Organizer, string)
    // {
    //     public string ToMessage => this switch
    //     {
    //         SharedKernelWithUnion.Attendee attendee =>
    //             $"I found an attendee with name: {attendee.Name} from Company {attendee.Company} and with email: {attendee.Email}",
    //
    //         SharedKernelWithUnion.Organizer organizer =>
    //             $"I found an organizer with name: {organizer.Name} from Community {organizer.Community}",
    //
    //         string => ""
    //     };
    // }
}