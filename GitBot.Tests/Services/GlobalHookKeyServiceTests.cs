namespace GitBot.Tests;

using GitBot.Domain;
using GitBot.InfraStructure;
using Moq;
public class GlobalHookKeyServiceTests
{
    private readonly Mock<IUserRepository> _repoMock;
    private readonly GlobalHookKeyService _usecase;
    public GlobalHookKeyServiceTests()
    {
        _repoMock = new Mock<IUserRepository>();
        _usecase = new GlobalHookKeyService(_repoMock.Object); 
    }

    [Fact]
    public async Task AddHookKey_TudoOK()
    {
        _repoMock.Setup(x => x.CarregarConfiguracao()).ReturnsAsync(new User
        {
            URL = "",
            PathUser = "",
            Branch = "",
            Commit = "",
            Hookkey = "A"
        });
        _repoMock.Setup(x => x.Create(It.IsAny<User>())).ReturnsAsync(true);

        var result = await _usecase.AddHookKey("del");
        Assert.True(result);
    }
}
