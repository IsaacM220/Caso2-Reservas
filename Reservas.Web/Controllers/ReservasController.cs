using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

public class ReservasController : Controller
{
    private readonly IServicioReservas _servicio;
    private readonly IRepositorioReservas _repoReservas;
    private readonly IRepositorioSalas _repoSalas;

    public ReservasController(IServicioReservas servicio, IRepositorioReservas repoReservas, IRepositorioSalas repoSalas)
    {
        _servicio = servicio;
        _repoReservas = repoReservas;
        _repoSalas = repoSalas;
    }

    public IActionResult Index() => View(Mapear(_servicio.MisReservas(User.Identity!.Name!)));

    [HttpGet]
    public IActionResult Crear(int? salaId)
    {
        ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
        var inicio = DateTime.Now.AddDays(1).Date.AddHours(9);
        return View(new NuevaReservaVm { SalaId = salaId ?? 0, Inicio = inicio, Fin = inicio.AddHours(1) });
    }

    [HttpPost]
    public IActionResult Crear(NuevaReservaVm vm)
    {
        var reserva = new Reserva
        {
            SalaId = vm.SalaId,
            UsuarioCorreo = User.Identity!.Name!,
            Inicio = vm.Inicio.GetValueOrDefault(),
            Fin = vm.Fin.GetValueOrDefault(),
            Motivo = vm.Motivo
        };

        // ¿La sala ya está ocupada a la hora de inicio?
        var ocupada = _repoReservas.ObtenerTodas().Any(r =>
            r.SalaId == reserva.SalaId
            && r.Estado == EstadoReserva.Confirmada
            && reserva.Inicio >= r.Inicio
            && reserva.Inicio < r.Fin);

        if (ocupada)
        {
            ModelState.AddModelError(string.Empty, "La sala ya está reservada en ese horario.");
            ViewBag.Salas = _repoSalas.ObtenerTodas().Where(s => s.Activa).ToList();
            return View(vm);
        }

        _repoReservas.Agregar(reserva);
        TempData["Exito"] = "Reserva creada.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Detalle(int id)
    {
        try
        {
            var reserva = _servicio.Obtener(id, User.Identity!.Name!, EsAdmin);
            return View(MapearUna(reserva));
        }
        catch (NoEncontradoException) { return NotFound(); }
        catch (AccesoDenegadoException) { return Forbid(); }
    }

    [HttpPost]
    public IActionResult Cancelar(int id)
    {
        try
        {
            _servicio.Cancelar(id, User.Identity!.Name!, EsAdmin);
        }
        catch (NoEncontradoException) { return NotFound(); }
        catch (AccesoDenegadoException) { return Forbid(); }

        TempData["Exito"] = "Reserva cancelada.";
        return RedirectToAction(nameof(Index));
    }

    private bool EsAdmin => User.IsInRole(nameof(RolUsuario.Admin));

    private ReservaVm MapearUna(Reserva r)
    {
        var sala = _repoSalas.ObtenerPorId(r.SalaId);
        return new ReservaVm
        {
            Id = r.Id,
            SalaNombre = sala?.Nombre ?? "Sala desconocida",
            UsuarioCorreo = r.UsuarioCorreo,
            Inicio = r.Inicio,
            Fin = r.Fin,
            Motivo = r.Motivo,
            Estado = r.Estado.ToString()
        };
    }

    private List<ReservaVm> Mapear(IEnumerable<Reserva> reservas) => reservas.Select(MapearUna).ToList();
}
