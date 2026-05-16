using BusinessLogic.Enums;
using BusinessLogic.Interface;
using BusinessLogic.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly IPrediccionService _prediccionService;
    private readonly IModoPrediccionService _modoPrediccionService;

    public HomeController(IPrediccionService prediccionService, IModoPrediccionService modoPrediccionService)
    {
        _prediccionService = prediccionService;
        _modoPrediccionService = modoPrediccionService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new HomeViewModel
        {
            ModoActual = _modoPrediccionService.ModoActual
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Index(HomeViewModel vm)
    {
        vm.ModoActual = _modoPrediccionService.ModoActual;

        if (!ModelState.IsValid)
        {
            var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            vm.ErrorGeneral = string.Join(" | ", errores); 
            
            return View(vm);
        }

        var datos = vm.DatosParseados;

        try
        {
            switch (vm.ModoActual)
            {
                case ModoPrediccion.SMA:
                    vm.ResultadoSMA = _prediccionService.CalcularSMA(datos);
                    break;
                case ModoPrediccion.RegresionLineal:
                    vm.ResultadoRegresionLineal = _prediccionService.CalcularRegresionLineal(datos);
                    break;
                case ModoPrediccion.VariacionPorcentual:
                    vm.ResultadoVariacionPorcentual = _prediccionService.CalcularVariacionPorcentual(datos);
                    break;
                case ModoPrediccion.DeteccionTendencia:
                    vm.ResultadoDeteccionTendencia = _prediccionService.CalcularDeteccionTendencia(datos);
                    break;
            }
        }
        catch (Exception ex)
        {
            vm.ErrorGeneral = $"Error al calcular: {ex.Message}";
        }

        return View(vm);
    }
}