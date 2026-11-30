namespace SearchPeople;

public static class SearchWithUnion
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
    
    private static SharedKernelWithUnion.Person LookForPerson(string name)
    {
        var attendee = SharedKernelWithUnion.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return attendee;

        var organizer = SharedKernelWithUnion.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (organizer is not null)
            return organizer;
        
        return $"No person found with name {name}";
    }

}