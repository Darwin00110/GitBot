namespace GitBot.Domain;

public interface IUserRepository
{
    public Task<bool> Create(User data);
    public Task <User> CarregarConfiguracao();
}
