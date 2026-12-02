using Lena.Core;

namespace SearchPeople;

public static class SearchWithResultAndInterface
{
    public static void Run()
    {
        do
        {
            Console.Write("Enter name to look up: ");
            var nameToSearch = Console.ReadLine()!;
            
            var personResult = LookForPerson(nameToSearch);

            var message = personResult.Match(
                person => person switch
                {
                    SharedKernelWithInterface.Attendee attendee =>
                        $"I found an attendee with name: {attendee.Name} from Company {attendee.Company} and with email: {attendee.Email}",

                    SharedKernelWithInterface.Organizer organizer =>
                        $"I found an organizer with name: {organizer.Name} from Community {organizer.Community}",

                    _ => $"I found a person with name: {person.Name}"
                },
                error => error.Message);

            Console.WriteLine(message);

        } while (true);
    }

    private static Result<SharedKernelWithInterface.IPerson> LookForPerson(string name)
    {
        var attendee = SharedKernelWithInterface.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return Result<SharedKernelWithInterface.IPerson>.Success(attendee);

        var organizer = SharedKernelWithInterface.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        
        return organizer is not null 
            ? Result<SharedKernelWithInterface.IPerson>.Success(organizer) 
            : Result<SharedKernelWithInterface.IPerson>.Error($"No person found with name {name}");
    }   
}