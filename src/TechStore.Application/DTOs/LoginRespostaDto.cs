namespace TechStore.Application.DTOs;

public class LoginRespostaDto
{
    public string Token { get; set; } = string.Empty;

    public string Usuario { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;

    public DateTime ExpiraEm { get; set; }
}
