using BusinessLogic.Enums;

namespace BusinessLogic.Helpers;

public static class ModoPrediccionHelper
{
    public static string ObtenerNombreVisible(this ModoPrediccion modo) => modo switch
    {
        ModoPrediccion.SMA => "Promedio Móvil Simple (SMA)",
        ModoPrediccion.RegresionLineal => "Regresión Lineal",
        ModoPrediccion.VariacionPorcentual => "Variación Porcentual",
        ModoPrediccion.DeteccionTendencia => "Detección de Tendencia",
        _ => modo.ToString()
    };
}