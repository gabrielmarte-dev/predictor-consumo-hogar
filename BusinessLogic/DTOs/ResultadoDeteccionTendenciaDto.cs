namespace BusinessLogic.DTOs;

public class ResultadoDeteccionTendenciaDto
{
    public int MesesQueSubieron { get; set; }
    public int MesesQueBajaron { get; set; }
    public int MesesEstables { get; set; }
    public string TendenciaGeneral { get; set; } = string.Empty;
}
