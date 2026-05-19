using BusinessLogic.DTOs;
using BusinessLogic.Interface;

namespace BusinessLogic.Services;

public class PrediccionService : IPrediccionService
{
    public ResultadoSMADto CalcularSMA(List<ConsumoMensualDto> datos)
    {
        var ultimos3 = datos.TakeLast(3).Select(d => d.Consumo).ToList();
        double promedio = ultimos3.Average();
        double ultimoConsumo = datos.Last().Consumo;

        string tendencia;
        if (promedio > ultimoConsumo)
            tendencia = "Alcista";
        else if (promedio < ultimoConsumo)
            tendencia = "Bajista";
        else
            tendencia = "Estable";

        return new ResultadoSMADto
        {
            PromedioCalculado = Math.Round(promedio, 2),
            ConsumoEstimadoSiguienteMes = Math.Round(promedio, 2),
            Tendencia = tendencia
        };
    }

    public ResultadoRegresionLinealDto CalcularRegresionLineal(List<ConsumoMensualDto> datos)
    {
        int n = datos.Count;
        // x = indice del mes (1..n), y = consumo
        double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;

        for (int i = 0; i < n; i++)
        {
            double x = i + 1;
            double y = datos[i].Consumo;
            sumX += x;
            sumY += y;
            sumXY += x * y;
            sumX2 += x * x;
        }

        double xPromedio = sumX / n;
        double yPromedio = sumY / n;

        double denominador = sumX2 - (sumX * sumX) / n;
        double pendiente = denominador != 0
            ? (sumXY - (sumX * sumY) / n) / denominador
            : 0;

        double intercepto = yPromedio - pendiente * xPromedio;

        // Predecir mes 13
        double consumoMes13 = pendiente * (n + 1) + intercepto;

        string tendencia;
        if (pendiente > 0)
            tendencia = "Alcista";
        else if (pendiente < 0)
            tendencia = "Bajista";
        else
            tendencia = "Estable";

        return new ResultadoRegresionLinealDto
        {
            ConsumoEstimadoMes13 = Math.Round(consumoMes13, 2),
            Pendiente = Math.Round(pendiente, 4),
            Tendencia = tendencia
        };
    }

    public ResultadoVariacionPorcentualDto CalcularVariacionPorcentual(List<ConsumoMensualDto> datos)
    {
        var variaciones = new List<VariacionMensualDto>();
        var variacionesValidas = new List<double>();

        for (int i = 0; i < datos.Count; i++)
        {
            var item = new VariacionMensualDto
            {
                NumeroMes = i + 1,
                Fecha = datos[i].Fecha,
                Consumo = datos[i].Consumo
            };

            if (i == 0)
            {
                item.VariacionPorcentual = null;
                item.EsCalculable = false;
            }
            else
            {
                double consumoAnterior = datos[i - 1].Consumo;
                if (consumoAnterior == 0)
                {
                    item.EsCalculable = false;
                    item.VariacionPorcentual = null;
                }
                else
                {
                    double variacion = ((datos[i].Consumo - consumoAnterior) / consumoAnterior) * 100;
                    item.VariacionPorcentual = Math.Round(variacion, 2);
                    item.EsCalculable = true;
                    variacionesValidas.Add(variacion);
                }
            }

            variaciones.Add(item);
        }

        double promedioVariacion = variacionesValidas.Count > 0
            ? Math.Round(variacionesValidas.Average(), 2)
            : 0;

        string tendencia;
        if (promedioVariacion > 1)
            tendencia = "El consumo general está aumentando";
        else if (promedioVariacion < -1)
            tendencia = "El consumo general está disminuyendo";
        else
            tendencia = "El consumo general permanece estable";

        return new ResultadoVariacionPorcentualDto
        {
            Variaciones = variaciones,
            PromedioVariacion = promedioVariacion,
            Tendencia = tendencia
        };
    }

    public ResultadoDeteccionTendenciaDto CalcularDeteccionTendencia(List<ConsumoMensualDto> datos)
    {
        int subieron = 0, bajaron = 0, estables = 0;

        for (int i = 1; i < datos.Count; i++)
        {
            double actual = datos[i].Consumo;
            double anterior = datos[i - 1].Consumo;

            if (actual > anterior)
                subieron++;
            else if (actual < anterior)
                bajaron++;
            else
                estables++;
        }

        string tendenciaGeneral;
        if (subieron > bajaron && subieron > estables)
            tendenciaGeneral = "Alcista";
        else if (bajaron > subieron && bajaron > estables)
            tendenciaGeneral = "Bajista";
        else if (estables >= subieron && estables >= bajaron)
            tendenciaGeneral = "Estable";
        else if (subieron >= bajaron)
            tendenciaGeneral = "Alcista";
        else
            tendenciaGeneral = "Bajista";

        return new ResultadoDeteccionTendenciaDto
        {
            MesesQueSubieron = subieron,
            MesesQueBajaron = bajaron,
            MesesEstables = estables,
            TendenciaGeneral = tendenciaGeneral
        };
    }
}
