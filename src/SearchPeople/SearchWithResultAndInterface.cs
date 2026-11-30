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
            
            var person = LookForPerson(nameToSearch);
            
            Console.WriteLine($"Name: {person}");

        } while (true);
    }

    private static Result<SharedKernelWithInterface.IPerson> LookForPerson(string name)
    {
        var attendee = SharedKernelWithInterface.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return Result<SharedKernelWithInterface.IPerson>.Success(attendee);

        var organizer = SharedKernelWithInterface.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (organizer is not null)
            return Result<SharedKernelWithInterface.IPerson>.Success(organizer);
            
        return Result<SharedKernelWithInterface.IPerson>.Error($"No person found with name {name}");
    }   
}