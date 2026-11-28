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
//     new("Lorenzo Barbieri", "GenioDelMale")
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
//         person =>
//         {
//             return person switch
//             {
//                 Attendee attendee =>
//                     $"I found an attendee with name: {attendee.Name} from Company {attendee.Company} and with email:  {attendee.Email}",
//
//                 Organizer organizer =>
//                     $"I found an organizer with name: {organizer.Name} from Community {organizer.Community}"
//             };
//         },
//         _ => $"No person found with name {nameToSearch}");
//
//     Console.WriteLine(message);
//
// } while (true);
//
// Result<Person> LookPeople(string name)
// {
//     var attendee = attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
//     if (attendee is not null)
//         return Result<Person>.Success(attendee);
//
//     var organizer = organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
//     if (organizer is not null)
//         return Result<Person>.Success(organizer);
//         
//     return Result<Person>.Error($"No person found with name {name}");
// }
//
// record Attendee(string Name, string Email, string Company);
// record Organizer(string Name, string Community);
//
// union Person(Attendee, Organizer);