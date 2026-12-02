namespace SearchPeople;

public static class SearchWithUnion
{
    public static void Run()
    {
        do
        {
            Console.Write("Enter name to look up: ");
            var nameToSearch = Console.ReadLine()!;
            
            var personResult = LookForPerson(nameToSearch);

            var message = personResult switch
            {
                SharedKernelWithUnion.Attendee attendee =>
                    $"I found an attendee with name: {attendee.Name} from Company {attendee.Company} and with email: {attendee.Email}",

                SharedKernelWithUnion.Organizer organizer =>
                    $"I found an organizer with name: {organizer.Name} from Community {organizer.Community}",

                string => ""
            };
            
            //Console.WriteLine(personResult.ToMessage);
            Console.WriteLine(message);
            
        } while (true);
    }
    
    private static SharedKernelWithUnion.Person LookForPerson(string name)
    {
        var attendee = SharedKernelWithUnion.Attendees.FirstOrDefault(a => a.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
        if (attendee is not null)
            return attendee;

        var organizer = SharedKernelWithUnion.Organizers.FirstOrDefault(o => o.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        
        return organizer is not null
            ? organizer
            : $"No person found with name {name}";
    }
}