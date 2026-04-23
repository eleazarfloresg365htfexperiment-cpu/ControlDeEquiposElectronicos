using ControlDeEquiposElectronicos.Services;

namespace ControlDeEquiposElectronicos.ViewModels;

public class EquiposViewModel
{
    private readonly SessionService _sessionService;

    public EquiposViewModel(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public string Nickname => _sessionService.CurrentUser.Nickname;
    public string Rol => _sessionService.CurrentUser.Rol;

    public bool PuedeRegistrarEquipo => _sessionService.CurrentUser.PuedeRegistrarEquipo;
    public bool PuedeEditarEquipo => _sessionService.CurrentUser.PuedeEditarEquipo;
    public bool PuedeEliminarEquipo => _sessionService.CurrentUser.PuedeEliminarEquipo;
    public bool PuedeAsignarUbicacion => _sessionService.CurrentUser.PuedeAsignarUbicacion;
    public bool PuedeVerHistorialEquipos => _sessionService.CurrentUser.PuedeVerHistorialEquipos;

    public bool PuedeVerConfiguracion => _sessionService.CurrentUser.PuedeVerConfiguracion;
}