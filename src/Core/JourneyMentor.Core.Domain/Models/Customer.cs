namespace JourneyMentor.Core.Domain.Models;

public class Customer : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string Name { get; private set; }

    private Customer(Guid id, string email, string name)
    {
        Id = id;
        Email = email;
        Name = name;
    }

    public static Customer Create(string email, string name)
    {
        // Add validation and domain logic here
        return new Customer(Guid.NewGuid(), email, name);
    }
}
