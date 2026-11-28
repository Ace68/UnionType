// using Lena.Core;
//
// List<Attendee> attendees =
// [
//     new("Alberto Acerbis", "aa@intre.it", "Intre"),
//     new("Alberto Mori", "am@codiceplastico.com", "CodicePlastico")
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
//     var personResult = LookPeople(nameToSearch);
//     
//     var message = personResult.Match(
//         person => $"Name: {person.Name}",
//         _ => $"No person found with name {nameToSearch}");
//
//     Console.WriteLine(message);
//
// } while (true);
//
// Result<IPerson> LookPeople(string name)
// {
//     var attendee = attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
//     if (attendee is not null)
//         return Result<IPerson>.Success(attendee);
//
//     var organizer = organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
//     if (organizer is not null)
//         return Result<IPerson>.Success(organizer);
//         
//     return Result<IPerson>.Error($"No person found with name {name}");
// }
//
// record Attendee(string Name, string Email, string Company) : IPerson;
// record Organizer(string Name, string Community) : IPerson;
//
// interface IPerson { string Name { get; } }