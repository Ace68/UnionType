List<Attendee> attendees =
[
    new("Alberto Acerbis", "aa@intre.it", "Intre"),
    new("Alberto Mori", "am@codiceplastico.com", "CodicePlastico")
];

List<Organizer> organizers =
[
    new("Andrea Saltarello", "Improove"),
    new("Lorenzo Barbieri", "GenioDelMale")
];

do
{
    Console.Write("Enter name to look up: ");
    var nameToSearch = Console.ReadLine()!;
    if (string.IsNullOrWhiteSpace(nameToSearch))
        continue;
    
    var personResult = LookPeople(nameToSearch);
    
// #pragma warning disable CS8655
    var message = personResult switch
            {
                Attendee attendee =>
                    $"I found an attendee with name: {attendee.Name} from Company {attendee.Company} and with email:  {attendee.Email}",

                Organizer organizer =>
                    $"I found an organizer with name: {organizer.Name} from Community {organizer.Community}",
                
                string s => s
            };

    Console.WriteLine(message);

} while (true);

Person LookPeople(string name)
{
    var attendee = attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
    if (attendee is not null)
        return attendee;

    var organizer = organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
    if (organizer is not null)
        return organizer;
        
    return $"No person found with name {name}";
}

record Attendee(string Name, string Email, string Company);
record Organizer(string Name, string Community);

union Person(Attendee, Organizer, string);