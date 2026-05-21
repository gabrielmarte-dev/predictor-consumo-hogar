namespace BusinessLogic.DTOs;

public class ResultadoVariacionPorcentualDto
{
    public List<VariacionMensualDto> Variaciones { get; set; } = new();
    public double PromedioVariacion { get; set; }
    public string Tendencia { get; set; } = string.Empty;
}