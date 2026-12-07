using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIGEMAV.Models.Data;
using SIGEMAV.Models.Entities;
using SIGEMAV.Models.ViewModels.Maquinaria;
using SIGEMAV.Services.Implementations.Maquinaria;
using System.Drawing;
using System.Security.Claims;
using static SIGEMAV.Areas.Maquinaria.DTOs.DTOs;

namespace SIGEMAV.Areas.Maquinaria.Controllers
{
    //nuevos cambios
    [Area("Maquinaria")]
    [Authorize(Roles = "AdminMaquinaria,Sysadmin,AreaOperativa")]
    public class UnidadVehicularController : Controller
    {

        private readonly MaquinariaService _maquinariaService;
        private readonly BdSigeMavContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UnidadVehicularController(MaquinariaService maquinariaService, BdSigeMavContext context, IHttpContextAccessor httpContextAccessor)
        {
            _maquinariaService = maquinariaService;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        //public async Task<IActionResult> Index(int pagina = 1)
        //{
        //    const int registrosPorPagina = 10;

        //    var vehiculos = await _maquinariaService.ObtenerVehiculos(
        //        pagina,
        //        registrosPorPagina);

        //    return View(vehiculos);
        //}



        public async Task<IActionResult> Index(
             string? busqueda,
             int? marcaId,
             int? modeloId,
             int? anioDesde,
             int? anioHasta,
             int? areaId,
             int? municipioId,
             int pagina = 1)
        {
            if (anioDesde.HasValue &&
                anioHasta.HasValue &&
                anioDesde > anioHasta)
            {
                TempData["Error"] =
                    "El año inicial no puede ser mayor al año final.";

                // intercambiamos los valores para no romper la búsqueda
                (anioDesde, anioHasta) = (anioHasta, anioDesde);
            }

            var modelo = await _maquinariaService.ObtenerVehiculos(
                pagina: pagina,
                busqueda: busqueda,
                marcaId: marcaId,
                modeloId: modeloId,
                anioDesde: anioDesde,
                anioHasta: anioHasta,
                areaId: areaId,
                municipioId: municipioId);

            ViewBag.Busqueda = busqueda;
            ViewBag.MarcaId = marcaId;
            ViewBag.ModeloId = modeloId;
            ViewBag.AnioDesde = anioDesde;
            ViewBag.AnioHasta = anioHasta;
            ViewBag.AreaId = areaId;
            ViewBag.MunicipioId = municipioId;

            ViewBag.Marcas =
                await _maquinariaService.ObtenerMarcas();

            ViewBag.Modelos =
                marcaId.HasValue
                    ? await _maquinariaService.ObtenerModelosPorMarca(marcaId.Value)
                    : new List<SelectListItem>();

            ViewBag.Anios =
                await _maquinariaService.ObtenerAnios();

            ViewBag.Areas =
                await _maquinariaService.ObtenerAreas();

            ViewBag.Municipios =
                await _maquinariaService.ObtenerMunicipios();

            return View(modelo);
        }





        //[HttpGet]
        //public async Task<JsonResult> ObtenerModelosPorMarca(int marcaId)
        //{
        //    var modelos =
        //        await _maquinariaService
        //            .ObtenerModelosPorMarca(
        //                marcaId);

        //    return Json(modelos);
        //}





        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var usuarioGuid = Guid.TryParse(
                    _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out var guid)
                    ? guid
                    : (Guid?)null;

                var contexto = await _maquinariaService.ObtenerContextoPermisosUsuarioAsync(usuarioGuid);

                var vm = new UnidadVehicularCreateViewModel
                {
                    EsUsuarioDeMaquinaria = contexto.EsUsuarioDeMaquinaria,
                    EsUsuarioDeAreaOperativa = contexto.EsUsuarioDeAreaOperativa,
                    IdArea = (!contexto.EsUsuarioDeMaquinaria && contexto.AreaIds.Any())
                        ? contexto.AreaIds.First()
                        : null
                };

                ViewBag.EsUsuarioDeMaquinaria = contexto.EsUsuarioDeMaquinaria;
                ViewBag.EsUsuarioDeAreaOperativa = contexto.EsUsuarioDeAreaOperativa;

                await CargarCombos(vm);

                return View(vm);
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;

                if (msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = msg["WARNING|".Length..].Trim();
                }
                else
                {
                    TempData["Error"] = string.IsNullOrWhiteSpace(msg)
                        ? "Ocurrió un error al cargar el formulario de alta de unidad vehicular."
                        : msg.Trim();
                }

                return RedirectToAction(nameof(Index));
            }
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UnidadVehicularCreateViewModel vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await CargarCombos(vm);
                    return View(vm);
                }

                var dto = new UnidadVehicularCreateDto
                {
                    NumeroSerie = vm.NumeroSerie,
                    PlacaActual = vm.PlacaActual,
                    NumeroEconomico = vm.NumeroEconomico,
                    MarcaId = (int)vm.IdMarca!,
                    ModeloId = (int)vm.IdModelo!,
                    AnioId = (int)vm.IdAnio!,
                    ColorId = (int)vm.IdColor!,
                    MunicipioId = (int)vm.IdMunicipio!,
                    AreaId = vm.IdArea ?? 0,
                    TransmisionId = (int)vm.IdTransmision!,
                    CilindroId = (int)vm.IdCilindro!
                };

                var resultado = await _maquinariaService.CrearVehiculo(dto);

                if (!resultado.Exitoso)
                {
                    var mensajeLimpio = resultado.Mensaje?.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase) == true
                        ? resultado.Mensaje["WARNING|".Length..].Trim()
                        : (resultado.Mensaje ?? "No fue posible registrar el vehículo.");

                    ModelState.AddModelError(string.Empty, mensajeLimpio);
                    TempData["Warning"] = mensajeLimpio;

                    await CargarCombos(vm);
                    return View(vm);
                }

                TempData["Success"] = resultado.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;
                var esWarning = msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase);
                var limpio = esWarning ? msg["WARNING|".Length..].Trim() : msg.Trim();

                if (string.IsNullOrWhiteSpace(limpio))
                {
                    limpio = "Ocurrió un error inesperado al procesar el registro de la unidad vehicular.";
                }

                ModelState.AddModelError(string.Empty, limpio);
                if (esWarning)
                {
                    TempData["Warning"] = limpio;
                }
                else
                {
                    TempData["Error"] = limpio;
                }

                await CargarCombos(vm);
                return View(vm);
            }
        }







        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var vehiculo = await _maquinariaService.ObtenerVehiculoEditar(id);

                if (vehiculo == null)
                {
                    TempData["Warning"] = "El vehículo no fue encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                await CargarCombos(vehiculo);

                return View(vehiculo);
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;
                if (msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = msg["WARNING|".Length..].Trim();
                }
                else
                {
                    TempData["Error"] = string.IsNullOrWhiteSpace(msg)
                        ? "Ocurrió un error al cargar el vehículo para edición."
                        : msg.Trim();
                }

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UnidadVehicularCreateViewModel vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await CargarCombos(vm);
                    return View(vm);
                }

                var dto = new UnidadVehicularEditDto
                {
                    IdUnidadVehicular = (int)vm.IdUnidadVehicular!,
                    NumeroSerie = vm.NumeroSerie,
                    PlacaActual = vm.PlacaActual,
                    NumeroEconomico = vm.NumeroEconomico,
                    IdMarca = (int)vm.IdMarca!,
                    IdModelo = (int)vm.IdModelo!,
                    IdAnio = (int)vm.IdAnio!,
                    IdColor = (int)vm.IdColor!,
                    IdMunicipio = (int)vm.IdMunicipio!,
                    IdArea = vm.IdArea ?? 0,
                    IdTransmision = (int)vm.IdTransmision!,
                    IdCilindro = (int)vm.IdCilindro!
                };

                var resultado = await _maquinariaService.EditarVehiculo(dto);

                if (!resultado.Exitoso)
                {
                    var raw = resultado.Mensaje ?? string.Empty;
                    var esWarning = raw.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase);
                    var mensajeLimpio = esWarning ? raw["WARNING|".Length..].Trim() : raw.Trim();

                    if (string.IsNullOrWhiteSpace(mensajeLimpio))
                    {
                        mensajeLimpio = "No fue posible actualizar el vehículo.";
                    }

                    ModelState.AddModelError(string.Empty, mensajeLimpio);
                    if (esWarning)
                    {
                        TempData["Warning"] = mensajeLimpio;
                    }
                    else
                    {
                        TempData["Error"] = mensajeLimpio;
                    }

                    await CargarCombos(vm);
                    return View(vm);
                }

                TempData["Success"] = resultado.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;
                var esWarning = msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase);
                var limpio = esWarning ? msg["WARNING|".Length..].Trim() : msg.Trim();

                if (string.IsNullOrWhiteSpace(limpio))
                {
                    limpio = "Ocurrió un error inesperado al actualizar el vehículo.";
                }

                ModelState.AddModelError(string.Empty, limpio);
                if (esWarning)
                {
                    TempData["Warning"] = limpio;
                }
                else
                {
                    TempData["Error"] = limpio;
                }

                await CargarCombos(vm);
                return View(vm);
            }
        }





        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Warning"] = "Identificador de unidad vehicular no válido.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = await _maquinariaService.ObtenerUnidadVehicularDetails(id);

                return View(vm);
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;

                if (msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = msg["WARNING|".Length..].Trim();
                }
                else
                {
                    TempData["Error"] = string.IsNullOrWhiteSpace(msg)
                        ? "Ocurrió un error al consultar el detalle de la unidad vehicular."
                        : msg.Trim();
                }

                return RedirectToAction(nameof(Index));
            }
        }






        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Warning"] = "Identificador de unidad vehicular no válido.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = await _maquinariaService.ObtenerEliminarAsync(id);

                if (vm == null)
                {
                    TempData["Warning"] = "La unidad vehicular no fue encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(vm);
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;

                if (msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["Warning"] = msg["WARNING|".Length..].Trim();
                }
                else
                {
                    TempData["Error"] = string.IsNullOrWhiteSpace(msg)
                        ? "Ocurrió un error al consultar la unidad vehicular a eliminar."
                        : msg.Trim();
                }

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(UnidadVehicularEliminarViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var vmActual = await _maquinariaService.ObtenerEliminarAsync(model.UnidadVehicularId);
                    return View(vmActual ?? model);
                }

                var dto = new UnidadVehicularEliminarDto
                {
                    UnidadVehicularId = model.UnidadVehicularId
                };

                var eliminado = await _maquinariaService.EliminarAsync(dto);

                if (!eliminado)
                {
                    const string mensaje = "No fue posible eliminar la unidad vehicular.";
                    ModelState.AddModelError(string.Empty, mensaje);
                    TempData["Error"] = mensaje;
                    var vmActual = await _maquinariaService.ObtenerEliminarAsync(model.UnidadVehicularId);
                    return View(vmActual ?? model);
                }

                TempData["Success"] = "Unidad vehicular eliminada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? string.Empty;
                var esWarning = msg.StartsWith("WARNING|", StringComparison.OrdinalIgnoreCase);
                var limpio = esWarning ? msg["WARNING|".Length..].Trim() : msg.Trim();

                if (string.IsNullOrWhiteSpace(limpio))
                {
                    limpio = "Ocurrió un error al eliminar la unidad vehicular.";
                }

                if (esWarning)
                {
                    TempData["Warning"] = limpio;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, limpio);
                TempData["Error"] = limpio;
                var vmActual = await _maquinariaService.ObtenerEliminarAsync(model.UnidadVehicularId);
                return View(vmActual ?? model);
            }
        }






        private async Task CargarCombos(UnidadVehicularCreateViewModel model)
        {
            model.Marcas = await _maquinariaService.ObtenerMarcas();

            model.Modelos = model.IdMarca.HasValue
                ? await _maquinariaService.ObtenerModelosPorMarca(model.IdMarca.Value)
                : new List<SelectListItem>();

            model.Anios = await _maquinariaService.ObtenerAnios();

            model.Colores = await _maquinariaService.ObtenerColores();

            model.Municipios = await _maquinariaService.ObtenerMunicipios();

            model.Areas = await _maquinariaService.ObtenerAreas();

            model.Transmisiones = await _maquinariaService.ObtenerTransmision();

            model.Cilindros = await _maquinariaService.ObtenerCilindro();
        }










        [HttpGet]
        public async Task<JsonResult> ObtenerModelosPorMarca(int marcaId)
        {
            var modelos =
                await _maquinariaService
                    .ObtenerModelosPorMarca(marcaId);

            return Json(
                modelos.Select(x => new
                {
                    value = x.Value,
                    text = x.Text
                }));
        }









    }


}

