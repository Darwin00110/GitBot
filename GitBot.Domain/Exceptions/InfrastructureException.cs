namespace GitBot.Domain;

public class InfrastructureException : Exception
{
    public InfrastructureException(string message) : base(message) {}
}
