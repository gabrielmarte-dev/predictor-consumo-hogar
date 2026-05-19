using BusinessLogic.DTOs;

namespace BusinessLogic.Interface;

public interface IPrediccionService
{
    ResultadoSMADto CalcularSMA(List<ConsumoMensualDto> datos);
    ResultadoRegresionLinealDto CalcularRegresionLineal(List<ConsumoMensualDto> datos);
    ResultadoVariacionPorcentualDto CalcularVariacionPorcentual(List<ConsumoMensualDto> datos);
    ResultadoDeteccionTendenciaDto CalcularDeteccionTendencia(List<ConsumoMensualDto> datos);
}