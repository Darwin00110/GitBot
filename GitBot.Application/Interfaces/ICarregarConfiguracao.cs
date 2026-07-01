using GitBot.Domain;

namespace GitBot.Application;

public interface ICarregarConfiguracao
{
    public Task<User> Execute();
}
