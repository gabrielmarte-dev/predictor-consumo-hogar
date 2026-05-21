namespace BusinessLogic.DTOs;

public class VariacionMensualDto
{
    public int NumeroMes { get; set; }
    public DateTime Fecha { get; set; }
    public double Consumo { get; set; }
    public double? VariacionPorcentual { get; set; }
    public bool EsCalculable { get; set; } = true;
}