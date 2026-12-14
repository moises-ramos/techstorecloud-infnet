using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces;

public interface IServicoDeAutenticacao
{
    LoginRespostaDto Autenticar(LoginEntradaDto entrada);
}
