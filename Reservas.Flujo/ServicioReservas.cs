using Reservas.Abstracciones;

namespace Reservas.Flujo;

public class ServicioReservas : IServicioReservas
{
    private readonly IRepositorioReservas _reservas;
    private readonly IRepositorioSalas _salas;

    public ServicioReservas(IRepositorioReservas reservas, IRepositorioSalas salas)
    {
        _reservas = reservas;
        _salas = salas;
    }

    public IReadOnlyList<Sala> ListarSalas() => _salas.ObtenerTodas();

    public Reserva Obtener(int id, string correoUsuario, bool esAdmin)
    {
        var reserva = _reservas.ObtenerPorId(id) ?? throw new NoEncontradoException("Reserva", id);

        var esDueno = string.Equals(reserva.UsuarioCorreo, correoUsuario, StringComparison.OrdinalIgnoreCase);
        if (!esDueno && !esAdmin)
            throw new AccesoDenegadoException();

        return reserva;
    }

    public void Cancelar(int id, string correoUsuario, bool esAdmin)
    {
        var reserva = Obtener(id, correoUsuario, esAdmin);
        reserva.Estado = EstadoReserva.Cancelada;
        _reservas.Actualizar(reserva);
    }

    public IReadOnlyList<Reserva> MisReservas(string correo) =>
        _reservas.ObtenerPorUsuario(correo).OrderBy(r => r.Inicio).ToList();

    public IReadOnlyList<Reserva> Todas() => _reservas.ObtenerTodas().OrderBy(r => r.Inicio).ToList();
}
