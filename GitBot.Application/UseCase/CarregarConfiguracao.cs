using GitBot.Domain;

namespace GitBot.Application;

public class CarregarConfiguracao : ICarregarConfiguracao
{
    private readonly IUserRepository _repo;
    public CarregarConfiguracao(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task<User> Execute()
    {
        return await _repo.CarregarConfiguracao();
    }
}
