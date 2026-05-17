using System.ComponentModel.DataAnnotations;
using BusinessLogic.Enums;
using BusinessLogic.Helpers;

namespace BusinessLogic.ViewModels;

public class ModosViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un modo de predicción.")]
    public ModoPrediccion ModoSeleccionado { get; set; }

    public List<ModoOpcionViewModel> Opciones { get; set; } = Enum.GetValues<ModoPrediccion>()
        .Select(m => new ModoOpcionViewModel 
        { 
            Valor = m, 
            Nombre = m.ObtenerNombreVisible() 
        }).ToList();

    public bool Guardado { get; set; } = false;
}