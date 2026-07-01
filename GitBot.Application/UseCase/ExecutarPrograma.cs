using GitBot.Domain;

namespace GitBot.Application;

public class ExecutarPrograma : IExecutarPrograma
{
    private readonly IGlobalHookKeyService _service;
    public ExecutarPrograma(IGlobalHookKeyService service)
    {
        _service = service;
    }
    public async Task<bool> Executar()
    {
        return await _service.Execute();
    }
}
