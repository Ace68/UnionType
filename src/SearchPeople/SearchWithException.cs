namespace SearchPeople;

public static class SearchWithException
{
    public static void Run()
    {
        do
        {
            Console.Write("Enter name to look up: ");
            var nameToSearch = Console.ReadLine()!;
            
            var personName = LookForPerson(nameToSearch);
            
            Console.WriteLine($"Name: {personName}");

        } while (true);
    }

    private static string LookForPerson(string name)
    {
        var attendee = SharedKernelWithInterface.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return attendee.Name;

        var organizer = SharedKernelWithInterface.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        
        return organizer is not null 
            ? organizer.Name 
            : throw new ArgumentException($"No organizer or attendee found with name {name}");
    }
}