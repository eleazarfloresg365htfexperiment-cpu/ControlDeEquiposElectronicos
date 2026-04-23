namespace ControlDeEquiposElectronicos.Services;

public class UserSession
{
    public string Nickname { get; set; } = "Carlos";
    public string Rol { get; set; } = "Administrador";

    public bool PuedeVerInicio { get; set; } = true;
    public bool PuedeVerEquipos { get; set; } = true;
    public bool PuedeVerMantenimiento { get; set; } = true;
    public bool PuedeVerReportes { get; set; } = true;
    public bool PuedeVerUbicaciones { get; set; } = true;
    public bool PuedeVerHistorial { get; set; } = true;
    public bool PuedeVerUsuarios { get; set; } = true;
    public bool PuedeVerConfiguracion { get; set; } = false;

    public bool PuedeRegistrarEquipo { get; set; } = true;
    public bool PuedeEditarEquipo { get; set; } = true;
    public bool PuedeEliminarEquipo { get; set; } = true;
    public bool PuedeAsignarUbicacion { get; set; } = true;
    public bool PuedeVerHistorialEquipos { get; set; } = true;
}
