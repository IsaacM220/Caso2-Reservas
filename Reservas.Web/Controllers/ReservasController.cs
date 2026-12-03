using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

public class ReservasController : Controller
{
    private readonly IServicioReservas _servicio;

    public ReservasController(IServicioReservas servicio) => _servicio = servicio;

    public IActionResult Index() => View(Mapear(_servicio.MisReservas(User.Identity!.Name!)));

    [HttpGet]
    public IActionResult Crear(int? salaId)
    {
        CargarSalasActivas();
        var inicio = DateTime.Now.AddDays(1).Date.AddHours(9);
        return View(new NuevaReservaVm { SalaId = salaId ?? 0, Inicio = inicio, Fin = inicio.AddHours(1) });
    }

    [HttpPost]
    public IActionResult Crear(NuevaReservaVm vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var datos = new NuevaReservaDto(vm.SalaId, vm.Inicio!.Value, vm.Fin!.Value, vm.Motivo);
                _servicio.Crear(datos, User.Identity!.Name!);
                TempData["Exito"] = "Reserva creada.";
                return RedirectToAction(nameof(Index));
            }
            catch (ReglaNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        CargarSalasActivas();
        return View(vm);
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

    private void CargarSalasActivas() =>
        ViewBag.Salas = _servicio.ListarSalas().Where(s => s.Activa).ToList();

    private ReservaVm MapearUna(Reserva r)
    {
        var sala = _servicio.ListarSalas().FirstOrDefault(s => s.Id == r.SalaId);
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
