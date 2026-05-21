namespace BusinessLogic.DTOs;

public class ResultadoSMADto
{
    public double PromedioCalculado { get; set; }
    public double ConsumoEstimadoSiguienteMes { get; set; }
    public string Tendencia { get; set; } = string.Empty;
}