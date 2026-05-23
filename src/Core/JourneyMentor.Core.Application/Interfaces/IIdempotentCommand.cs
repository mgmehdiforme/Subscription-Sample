namespace JourneyMentor.Core.Application.Interfaces;

public interface IIdempotentCommand
{
    Guid IdempotencyKey { get; }
}
