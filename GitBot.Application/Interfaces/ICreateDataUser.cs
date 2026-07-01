namespace GitBot.Application;

public interface ICreateDataUser
{
    public Task<bool> Execute(CreateUserRequest request);
}
