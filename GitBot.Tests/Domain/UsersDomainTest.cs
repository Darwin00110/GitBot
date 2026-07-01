using GitBot.Domain;

namespace GitBot.Tests;

public class UsersDomainTest
{

    [Fact]
    public void Validate_HookKey_CasoVazio()
    {
        var DataUser = new User
        {
            URL = "",
            PathUser = "",
            Commit = "",
            Branch = "",
            Hookkey = ""
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_HookKey());
        Assert.Equal("HookKey não pode estar vazio, insira uma tecla para acionar o programa, ou deixe a padrão", ex.Message);
    }

    [Fact]
    public void Validate_URL_CasoVazio()
    {
        var DataUser = new User
        {
            URL = "",
            PathUser = "",
            Commit = "",
            Branch = "",
            Hookkey = ""
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_Url());
        Assert.Equal("URL não pode estar vazia, campo obrigatorio.", ex.Message);
    }

    [Fact]
    public void Validate_URL_CasoNaoTenha_git()
    {
        var DataUser = new User
        {
            URL = "sssssssssssssss",
            PathUser = "",
            Commit = "",
            Branch = "",
            Hookkey = ""
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_Url());
        Assert.Equal("Formato da url invalido, ex: (https://github.com/{seu usuario}/{seu repositorio}.git)", ex.Message);
    }

    [Fact]
    public void Validate_URL_Caso_FormatoURL_Incorreto()
    {
        var DataUser = new User
        {
            URL = "ssssssssssssss.git",
            PathUser = "",
            Commit = "",
            Branch = "",
            Hookkey = ""
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_Url());
        Assert.Equal("Formato da url invalido, ex: (https://github.com/{seu usuario}/{seu repositorio}.git)", ex.Message);
    }
    [Fact]
    public void Validate_URL_Caso_TudoOK()
    {
        var DataUser = new User
        {
            URL = "https://ssssssssssssssssssss.git",
            PathUser = "",
            Commit = "",
            Branch = "",
            Hookkey = ""
        };
        var ex = Record.Exception(() => DataUser.Validate_Url());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_Branch_CasoVazio()
    {
        var DataUser = new User
        {
            URL = "",
            PathUser = "",
            Commit = "",
            Branch = ""
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_Branch());
        Assert.Equal("Tipo do Branch não pode estar vazio, campo obrigatorio", ex.Message);
    }

    [Fact]
    public void Validate_Branch_CasoTipoBranchErrado()
    {
        var DataUser = new User
        {
            URL = "",
            PathUser = "",
            Commit = "",
            Branch = "porta"
        };
        var ex = Assert.Throws<DomainException>(() => DataUser.Validate_Branch());
        Assert.Equal("Tipo inexistente de Branch, ex: (master, main)", ex.Message);
    }

    [Fact]
    public void Validate_Branch_CasoTudoOK()
    {
        var DataUser = new User
        {
            URL = "",
            PathUser = "",
            Commit = "",
            Branch = "main"
        };
        var ex = Record.Exception(() => DataUser.Validate_Branch());
        Assert.Null(ex);
    }
}
