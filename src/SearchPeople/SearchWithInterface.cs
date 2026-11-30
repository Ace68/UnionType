namespace SearchPeople;

public static class SearchWithInterface
{
    public static void Run()
    {
        do
        {
            Console.Write("Enter name to look up: ");
            var nameToSearch = Console.ReadLine()!;
            
            var person = LookForPerson(nameToSearch);
            
            Console.WriteLine($"Name: {person.Name}");

        } while (true);
    }
    
    private static SharedKernelWithInterface.IPerson LookForPerson(string name)
    {
        var attendee = SharedKernelWithInterface.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return attendee;

        var organizer = SharedKernelWithInterface.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (organizer is not null)
            return organizer;
            
        throw new ArgumentException($"No organizer found with name {name}");
    }
}