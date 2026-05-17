using System.ComponentModel.DataAnnotations;
using BusinessLogic.DTOs;
using BusinessLogic.Enums;
using BusinessLogic.Helpers;

namespace BusinessLogic.ViewModels;

public class HomeViewModel : IValidatableObject
{
    public ModoPrediccion ModoActual { get; set; } = ModoPrediccion.SMA;
    public string NombreModoActual => ModoActual.ObtenerNombreVisible();
    
    [Required(ErrorMessage = "El campo de datos no puede estar vacío.")]
    public string? DatosTextarea { get; set; }
    
    public ResultadoSMADto? ResultadoSMA { get; set; }
    public ResultadoRegresionLinealDto? ResultadoRegresionLineal { get; set; }
    public ResultadoVariacionPorcentualDto? ResultadoVariacionPorcentual { get; set; }
    public ResultadoDeteccionTendenciaDto? ResultadoDeteccionTendencia { get; set; }
    
    public bool TieneResultado =>
        ResultadoSMA != null ||
        ResultadoRegresionLineal != null ||
        ResultadoVariacionPorcentual != null ||
        ResultadoDeteccionTendencia != null;

    public string? ErrorGeneral { get; set; }

    public List<ConsumoMensualDto> DatosParseados { get; private set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errores = new List<ValidationResult>();
        DatosParseados.Clear();

        if (string.IsNullOrWhiteSpace(DatosTextarea))
            return errores;

        var lineas = DatosTextarea.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();

        if (lineas.Count != 12)
        {
            errores.Add(new ValidationResult($"Se requieren exactamente 12 registros de consumo. Se encontraron {lineas.Count}."));
            return errores;
        }

        for (int i = 0; i < lineas.Count; i++)
        {
            var partes = lineas[i].Split(',');
            if (partes.Length != 2)
            {
                errores.Add(new ValidationResult($"Fila {i + 1}: formato incorrecto. Use: YYYY-MM-DD, valor"));
                continue;
            }

            if (!DateTime.TryParse(partes[0].Trim(), out DateTime fecha))
            {
                errores.Add(new ValidationResult($"Fila {i + 1}: fecha inválida '{partes[0].Trim()}'."));
                continue;
            }

            if (!double.TryParse(partes[1].Trim(), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double consumo))
            {
                errores.Add(new ValidationResult($"Fila {i + 1}: consumo inválido '{partes[1].Trim()}'. Debe ser un número."));
                continue;
            }

            if (consumo < 0)
            {
                errores.Add(new ValidationResult($"Fila {i + 1}: No se permiten consumos negativos ({consumo})."));
                continue;
            }

            DatosParseados.Add(new ConsumoMensualDto { Fecha = fecha, Consumo = consumo });
        }

        if (errores.Any())
        {
            DatosParseados.Clear();
        }

        return errores;
    }
}