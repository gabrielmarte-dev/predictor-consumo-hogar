using BusinessLogic.Enums;

namespace BusinessLogic.Interface;

public interface IModoPrediccionService
{
    ModoPrediccion ModoActual { get; }
    void EstablecerModo(ModoPrediccion modo);
}