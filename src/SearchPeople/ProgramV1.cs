// List<Attendee> attendees =
// [
//     new("Alberto Acerbis", "alberto.acerbis@gmail.com", "Intre"),
//     new("Alberto Mori", "am@compnay.com", "CodicePlastico")
// ];
//
// List<Organizer> organizers =
// [
//     new("Andrea Saltarello", "Improove"),
//     new("Lorenzo Barbieri", "One man show")
// ];
//
// do
// {
//     Console.Write("Enter name to look up: ");
//     var nameToSearch = Console.ReadLine()!;
//     
//     var person = LookPeople(nameToSearch);
//     
//     Console.WriteLine($"Name: {person.Name}");
//
// } while (true);
//
// IPerson LookPeople(string name)
// {
//     var attendee = attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
//     if (attendee is not null)
//         return attendee;
//
//     var organizer = organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
//     if (organizer is not null)
//         return organizer;
//         
//     throw new ArgumentException($"No organizer found with name {name}");
// }
//
// record Attendee(string Name, string Email, string Company) : IPerson;
// record Organizer(string Name, string Community) : IPerson;
//
// interface IPerson { string Name { get; } }