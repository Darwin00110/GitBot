using GitBot.Domain;

namespace GitBot.Application;

public class CreateDataUser : ICreateDataUser
{
    private readonly IUserRepository _repo;
    public CreateDataUser(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task<bool> Execute(CreateUserRequest request)
    {
        var Data = new User
        {
            Hookkey = request.Hookkey,
            URL = request.URL,
            PathUser = request.PathUser,
            Branch = request.Branch,
            Commit = request.Commit,
            Path_GitIgnore = request.Path_GitIgnore,
            ArquivosAdicionais = request.ArquivosAdicionais
        };
        Data.Validate_Create();
        return await _repo.Create(Data);
    }
}
