namespace GitBot.Domain;

public interface IGlobalHookKeyService
{
    public Task<bool> AddHookKey(string key);
    public Task<bool> Execute();
}
