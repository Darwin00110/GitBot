namespace GitBot.Domain;

public class User
{
    public string Hookkey { get; set; } = "del";
    public required string URL { get; set; }
    public string ArquivosAdicionais { get; set; } = ".";
    public required string Commit { get; set; }
    public required string PathUser {get; set;}
    public required string Branch { get; set; }
    public string Path_GitIgnore { get; set; } = string.Empty;

    public void Validate_Create()
    {
        Validate_HookKey();
        Validate_Commit();
        Validate_Branch();
        Validate_Url();
    }
    public void Validate_HookKey()
    {
        if (string.IsNullOrEmpty(Hookkey))
        {
            throw new DomainException("HookKey não pode estar vazio, insira uma tecla para acionar o programa, ou deixe a padrão");
        }
    }

    public void Validate_Url()
    {
        if (string.IsNullOrEmpty(URL))
        {
            throw new DomainException("URL não pode estar vazia, campo obrigatorio.");
        }
        if (!URL.Contains(".git"))
        {
            throw new DomainException("Formato da url invalido, ex: (https://github.com/{seu usuario}/{seu repositorio}.git)");
        }
        if (!URL.Contains("https://"))
        {
            throw new DomainException("Formato da url invalido, ex: (https://github.com/{seu usuario}/{seu repositorio}.git)");
        }
    }
    public void Validate_Commit()
    {
        if (string.IsNullOrEmpty(Commit))
        {
            throw new DomainException("Message do Commit não pode estar vazia, campo obrigatorio.");
        }
    }
    public void Validate_Branch()
    {
        if (string.IsNullOrEmpty(Branch))
        {
            throw new DomainException("Tipo do Branch não pode estar vazio, campo obrigatorio");
        }
        if (!Branch.Contains("main") && !Branch.Contains("master"))
        {
            throw new DomainException("Tipo inexistente de Branch, ex: (master, main)");
        }
    }
}
