using Reservas.Abstracciones;

namespace Reservas.Flujo;

public class ServicioReservas : IServicioReservas
{
    private readonly IRepositorioReservas _reservas;
    private readonly IRepositorioSalas _salas;
    private readonly TimeProvider _reloj;

    public ServicioReservas(IRepositorioReservas reservas, IRepositorioSalas salas, TimeProvider reloj)
    {
        _reservas = reservas;
        _salas = salas;
        _reloj = reloj;
    }

    public IReadOnlyList<Sala> ListarSalas() => _salas.ObtenerTodas();

    public Reserva Crear(NuevaReservaDto datos, string correoUsuario)
    {
        var sala = _salas.ObtenerPorId(datos.SalaId)
            ?? throw new ReglaNegocioException("La sala seleccionada no existe.");
        if (!sala.Activa)
            throw new ReglaNegocioException("La sala no está disponible para reservas.");

        if (datos.Fin <= datos.Inicio)
            throw new ReglaNegocioException("La hora de fin debe ser posterior a la hora de inicio.");

        if (datos.Inicio < _reloj.GetLocalNow().DateTime)
            throw new ReglaNegocioException("No se puede reservar en el pasado.");

        var ocupada = _reservas.ObtenerTodas().Any(r =>
            r.SalaId == datos.SalaId
            && r.Estado == EstadoReserva.Confirmada
            && datos.Inicio < r.Fin
            && datos.Fin > r.Inicio);
        if (ocupada)
            throw new ReglaNegocioException("La sala ya está reservada en ese horario.");

        var reserva = new Reserva
        {
            SalaId = datos.SalaId,
            UsuarioCorreo = correoUsuario,
            Inicio = datos.Inicio,
            Fin = datos.Fin,
            Motivo = datos.Motivo.Trim()
        };
        _reservas.Agregar(reserva);
        return reserva;
    }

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
