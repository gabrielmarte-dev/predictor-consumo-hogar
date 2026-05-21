namespace BusinessLogic.DTOs;

public class ResultadoRegresionLinealDto
{
    public double ConsumoEstimadoMes13 { get; set; }
    public double Pendiente { get; set; }
    public string Tendencia { get; set; } = string.Empty;
}