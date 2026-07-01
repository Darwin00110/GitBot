using System.Text.Json;
using GitBot.Domain;

namespace GitBot.InfraStructure;

public class UserRepository : IUserRepository
{
    public string PathJSON = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "GitBot", "config.json");
    public async Task<bool> Create(User data)
    {
        var directory = Path.GetDirectoryName(PathJSON);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(PathJSON, json);
        return File.Exists(PathJSON);
    }
    public async Task<User> CarregarConfiguracao()
    {
        if (!File.Exists(PathJSON))
        {
            throw new InfrastructureException("Configuração anterior não encontrada, cadastre-se para carregar seus dados");
        }
        try
        {
            var content = await File.ReadAllTextAsync(PathJSON);
            var json = JsonSerializer.Deserialize<User>(content) ?? throw new InfrastructureException("Arquivo de configuração corrompido.");
            return new User
            {
                URL = json.URL,
                Commit = json.Commit,
                PathUser = json.PathUser,
                Branch = json.Branch,
                ArquivosAdicionais = json.ArquivosAdicionais,
                Hookkey = json.Hookkey,
                Path_GitIgnore = json.Path_GitIgnore
            };
        }
        catch (Exception e)
        {
            throw new InfrastructureException($"Repository Error: {e.Message}");
        }
    }
}
