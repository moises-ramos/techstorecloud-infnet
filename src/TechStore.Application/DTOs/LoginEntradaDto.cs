using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs;

public class LoginEntradaDto
{
    [Required(ErrorMessage = "O usuário é obrigatório.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}
