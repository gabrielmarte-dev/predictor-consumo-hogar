using BusinessLogic.Enums;
using BusinessLogic.Interface;

namespace BusinessLogic.Services;

public class ModoPrediccionService : IModoPrediccionService
{
    private ModoPrediccion _modoActual = ModoPrediccion.SMA;

    public ModoPrediccion ModoActual => _modoActual;

    public void EstablecerModo(ModoPrediccion modo)
    {
            _modoActual = modo;
    }
}