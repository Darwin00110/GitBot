using System.ComponentModel.DataAnnotations;

namespace GitBot.Application;

public class CreateUserRequest
{
    public string Hookkey { get; set; } = "del";
    [Required(ErrorMessage = "URL não pode estar vazia, campo obrigatorio.")]
    public required string URL { get; set; }
    [Required(ErrorMessage = "Path do usuario não pode estar vazio, campo obrigatorio")]
    public required string PathUser {get; set;}
    public string ArquivosAdicionais { get; set; } = "*";
    [Required(ErrorMessage = "Commit não pode estar vazia, campo obrigatorio.")]
    public required string Commit { get; set; }
    [Required(ErrorMessage = "Branch não pode estar vazia, campo obrigatorio.")]
    public required string Branch { get; set; }
    public string? Path_GitIgnore { get; set; }
}
