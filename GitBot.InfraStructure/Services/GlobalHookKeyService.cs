using System.Diagnostics;
using GitBot.Domain;

namespace GitBot.InfraStructure;

public class GlobalHookKeyService : IGlobalHookKeyService
{
    private readonly IUserRepository _repo;
    private static string PathExeHookKey = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "GitBot", "hookkey.exe");
    public GlobalHookKeyService(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task<bool> AddHookKey(string key)
    {
        var DataUser = await _repo.CarregarConfiguracao();
        DataUser.Hookkey = key;

        DataUser.Validate_HookKey();
        return await _repo.Create(DataUser);
    }
    public async Task<bool> Execute()
    {
        if (!File.Exists(PathExeHookKey))
        {
            throw new ServiceException("Error: O Arquivo critico do sistema para HookKey não existe, favor usar GitBot --install\n" +
            "para utilizar o programa");
        }
        try
        {
            var DataUser = await _repo.CarregarConfiguracao();
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = PathExeHookKey,
                Arguments = $"{DataUser.Hookkey} \"{DataUser.URL}\" \"{DataUser.PathUser}\" \"{DataUser.Commit}\" \"{DataUser.Branch}\" \"{DataUser.ArquivosAdicionais}\"",
                UseShellExecute = false,
            };
            Process processo = new Process
            {
                StartInfo = psi,
            };
            processo.Start();
            processo.WaitForExit();
            return true;
        }
        catch (Exception e)
        {
            throw new InfrastructureException($"Repository Error: {e.Message}");
        }
    }
}
