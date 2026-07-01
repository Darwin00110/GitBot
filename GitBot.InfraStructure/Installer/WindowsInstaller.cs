using System.Diagnostics;
using System.Text.Json;
using GitBot.Application;
using GitBot.Domain;

namespace GitBot.InfraStructure;

public class WindowsInstaller : IInstaller
{
    private static string PathDirGitBot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "GitBot");
    private static string PathJSONGitBot = Path.Combine(PathDirGitBot, "config.json");
    private static string PathExeHookKeyService = Path.Combine(PathDirGitBot, "hookkey.exe");

    private readonly IUserRepository _repo;
    public WindowsInstaller(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task Instalar(string PathExecutavel)
    {
        try
        {
            try
            {
                var DadosUser = await _repo.CarregarConfiguracao();
                if (!Directory.Exists(PathDirGitBot))
                {
                    Directory.CreateDirectory(PathDirGitBot);
                }
                if (!File.Exists(PathJSONGitBot))
                {
                    var content = new User
                    {
                        URL = DadosUser.URL,
                        Branch = DadosUser.Branch,
                        Commit = DadosUser.Commit,
                        PathUser = DadosUser.PathUser,
                        ArquivosAdicionais = DadosUser.ArquivosAdicionais,
                        Hookkey = DadosUser.Hookkey,
                        Path_GitIgnore = DadosUser.Path_GitIgnore
                    };
                    var json = JsonSerializer.Serialize(content, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    File.WriteAllText(PathJSONGitBot, json);
                }
            }
            catch (Exception)
            {
                if (!Directory.Exists(PathDirGitBot))
                {
                    Directory.CreateDirectory(PathDirGitBot);
                }
                if (!File.Exists(PathJSONGitBot))
                {
                    var content = new User
                    {
                        URL = "https://github.com/Darwin00110/GitBot.git",
                        Branch = "main",
                        Commit = "feat: Upload files for the repository",
                        ArquivosAdicionais = ".",
                        PathUser = Directory.GetCurrentDirectory()
                    };
                    var json = JsonSerializer.Serialize(content, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    File.WriteAllText(PathJSONGitBot, json);
                }
                if (!File.Exists(PathExeHookKeyService))
                {
                    File.Copy(PathExecutavel, PathExeHookKeyService, true);
                }
                Console.WriteLine("Instalação concluida.");
            }
        }
        catch (Exception e)
        {
            if (e.ToString().Contains("System.UnauthorizedAccessException"))
            {
                throw new ServiceException("Acesso não autorizado, abra o programa com privilegios de" +
                "Administrador para continuar...");
            }
            else
            {
                throw new ServiceException($"Service Error: {e.Message}");
            }
        }
    }
}
