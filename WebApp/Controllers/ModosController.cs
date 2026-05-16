using BusinessLogic.Helpers;
using BusinessLogic.Interface;
using BusinessLogic.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

public class ModosController : Controller
{
    private readonly IModoPrediccionService _modoPrediccionService;

    public ModosController(IModoPrediccionService modoPrediccionService)
    {
        _modoPrediccionService = modoPrediccionService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new ModosViewModel
        {
            ModoSeleccionado = _modoPrediccionService.ModoActual
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Index(ModosViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.ModoSeleccionado = _modoPrediccionService.ModoActual;
            return View(vm);
        }

        _modoPrediccionService.EstablecerModo(vm.ModoSeleccionado);
        vm.Guardado = true;
        vm.ModoSeleccionado = _modoPrediccionService.ModoActual;

        return View(vm);
    }
}
