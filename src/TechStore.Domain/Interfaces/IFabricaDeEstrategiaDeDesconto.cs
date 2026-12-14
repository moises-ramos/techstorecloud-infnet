using TechStore.Domain.Enums;

namespace TechStore.Domain.Interfaces;

public interface IFabricaDeEstrategiaDeDesconto
{
    IEstrategiaDeDesconto Criar(TipoDeDesconto tipo);
}
