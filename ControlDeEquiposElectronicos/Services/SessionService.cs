namespace ControlDeEquiposElectronicos.Services;

public class SessionService
{
    public UserSession CurrentUser { get; private set; }

    public SessionService()
    {
        // Usuario de prueba
        CurrentUser = new UserSession
        {
            Nickname = "Carlos",
            Rol = "Administrador",

            PuedeVerInicio = true,
            PuedeVerEquipos = true,
            PuedeVerMantenimiento = true,
            PuedeVerReportes = true,
            PuedeVerUbicaciones = true,
            PuedeVerHistorial = true,
            PuedeVerUsuarios = true,
            PuedeVerConfiguracion = false,

            PuedeRegistrarEquipo = true,
            PuedeEditarEquipo = true,
            PuedeEliminarEquipo = true,
            PuedeAsignarUbicacion = true,
            PuedeVerHistorialEquipos = true
        };
    }

    public void SetCurrentUser(UserSession user)
    {
        CurrentUser = user;
    }
}