using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGEMAV.Areas.Maquinaria.DTOs;
using SIGEMAV.Areas.Maquinaria.Funciones;
using SIGEMAV.Models.ViewModels.Maquinaria;
using System.Collections;
using System.Security.Claims;
using static SIGEMAV.Areas.Maquinaria.DTOs.DTOs;
using static SIGEMAV.Services.Implementations.Maquinaria.MaquinariaService;

namespace SIGEMAV.Services.Interfaces.Maquinaria
{

    public sealed record ContextoPermisosUsuario(
    Guid? UsuarioId,
    List<int> AreaIds,
    List<int> SubAreaIds,
    List<Guid> RoleIds,
    bool EsUsuarioDeMaquinaria,
    bool EsUsuarioDeAreaOperativa);


    public interface IMaquinariaService
    {
        //Task<PaginacionViewModel<UnidadVehicularViewModel>> ObtenerVehiculos(int pagina = 1, int registrosPorPagina = 10);

        Task<PaginacionViewModel<UnidadVehicularViewModel>> ObtenerVehiculos(
      int pagina = 1,
      int registrosPorPagina = 10,
      string? busqueda = null,
      int? marcaId = null,
      int? modeloId = null,
      int? anioDesde = null,
      int? anioHasta = null,
      int? areaId = null,
      int? municipioId = null);



        //catalogos
        Task<List<SelectListItem>> ObtenerAreasSelectList(int? seleccionado);
        Task<List<SelectListItem>> ObtenerEstatusSelectList(int? seleccionado);
        Task<List<SelectListItem>> ObtenerTiposMantenimientoSelectList(int? seleccionado);

        Task<List<SelectListItem>> ObtenerEstadosOdometro();

        Task<List<SolicitudMantenimientoDocumentoViewModel>> ObtenerDocumentosSolicitudMantenimiento(int solicitudMantenimientoId);


        //vehiculo
        Task<UnidadVehicularCreateViewModel> ObtenerVehiculoEditar(int id);
        Task<List<SelectListItem>> ObtenerModelosPorMarca(int marcaId);
        Task<ResultadoOperacionDto> CrearVehiculo(UnidadVehicularCreateDto dto);


        Task<ResultadoOperacionDto> EditarVehiculo(UnidadVehicularEditDto dto);
        Task<List<Select2Dto>> BuscarUnidadesVehiculares(string term);

        Task<PaginacionViewModel<MantenimientoViewModel>> ObtenerMantenimientos(int pagina = 1, int registrosPorPagina = 10);

        Task<List<SelectListItem>> ObtenerUnidadesVehicularesSelectList();

        //catalogos maquinaria
        Task<List<SelectListItem>> ObtenerTiposMantenimiento();
        Task<List<SelectListItem>> ObtenerTalleres();

        Task<List<SelectListItem>> ObtenerAreas();
        Task<List<SelectListItem>> ObtenerMarcas();

        Task<List<SelectListItem>> ObtenerAnios();

        Task<List<SelectListItem>> ObtenerTransmision();

        Task<List<SelectListItem>> ObtenerCilindro();
        Task<TipoCatalogoServicioIndexDto> ObtenerIndexTipoCatalogoServicioAsync(int pagina);

        Task<TipoCatalogoServicioEditViewModel> ObtenerTipoCatalogoServicioEditarAsync(int id);

        Task EditarTipoCatalogoServicioAsync(TipoCatalogoServicioEditDto dto);

        Task<TipoCatalogoServicioDeleteViewModel> ObtenerTipoCatalogoEliminarAsync(int id);

        Task EliminarTipoCatalogoAsync(int id);
        Task<ConceptoServicioIndexDto> ObtenerIndexConceptoServicioAsync(int pagina);

        Task<ConceptoServicioCostoIndexDto> ObtenerIndexConceptoServicioCostoAsync(int pagina);

        Task CrearTipoCatalogoServicioAsync(TipoCatalogoServicioCreateDto dto);


        Task<List<Select2ItemViewModel>> BusquedaRapidaUnidades(string? term);

        Task<PaginacionViewModel<SolicitudMantenimientoViewModel>> ObtenerSolicitudesMantenimiento(SolicitudMantenimientoFiltroViewModel filtro, int pagina = 1, int registrosPorPagina = 10);


        // Solicitudes de Mantenimiento
        Task EditarSolicitudMantenimiento(SolicitudMantenimientoEditDto dto, IEnumerable<IFormFile>? archivos);

        Task<SolicitudMantenimientoInfoDto> ObtenerSolicitudMantenimientoPorId(int id);

        Task<UnidadVehicularDetailsViewModel> ObtenerUnidadVehicularDetails(int id);


        Task<ResultadoCreacionSolicitudDto> CrearSolicitudMantenimiento(SolicitudMantenimientoCreateDto dto, IEnumerable<IFormFile>? archivos);

        Task<List<SelectListItem>> ObtenerEstatusSolicitudMantenimiento();

        Task<SolicitudMantenimientoDetallePageViewModel> ObtenerDetalleSolicitud(int solicitudId);

        Task<int?> ObtenerAreaPorUnidad(int unidadVehicularId);

        Task AutorizarSolicitudMantenimiento(int solicitudId);

        Task<string> ObtenerTextoUnidadVehicular(int unidadVehicularId);







        // Conceptos de Servicio

        Task<ConceptoServicioCostoDto> ObtenerCostoConceptoCreate(int unidadVehicularId, int conceptoServicioId);
        Task<List<SelectListItem>> ObtenerConceptosServicio(int tipoCatalogoServicioId);

        Task<ConceptoServicioCostoDto> ObtenerCostoConcepto(int solicitudId, int conceptoServicioId);

        Task AgregarConceptoSolicitud(SolicitudMantenimientoDetalleCreateDto dto);

        Task<List<int>> ObtenerConceptosYaRegistrados(int solicitudId);


        // Revision de Solicitud
        Task<RevisionSolicitudViewModel> ObtenerRevisionSolicitud(int solicitudId);
        Task RevisarSolicitud(RevisionSolicitudDto dto);


        // Rechazo de Solicitud
        Task<List<SelectListItem>> ObtenerTiposRechazo();


        Task<UnidadVehicularEliminarViewModel?> ObtenerEliminarAsync(int id);

        Task<bool> EliminarAsync(UnidadVehicularEliminarDto dto);




        // OBJETO DEL GASTO
        Task<IEnumerable<SelectListItem>> ObtenerObjetosGasto();





        // Conceptos de servicio combo
        Task<List<SelectListItem>> ObtenerTiposCatalogoServicio();

        Task CrearConceptoServicioAsync(ConceptoServicioCreateDto dto);


        Task<List<SelectListItem>> ObtenerConceptosServicioFiltrados(int unidadVehicularId);

        Task<ConceptoServicioEditViewModel> ObtenerConceptoServicioEdit(int id);

        Task<ResultadoOperacionDto> EditarConceptoServicio(ConceptoServicioEditDto dto);

        Task<List<SelectListItem>> ObtenerTiposCatalogoServicioSelect();

        Task<ConceptoServicioDeleteViewModel> ObtenerConceptoServicioDelete(int id);

        Task<ResultadoOperacionDto> EliminarConceptoServicio(int id);


        Task<ResultadoOperacionDto> CrearConceptoServicioCosto(ConceptoServicioCostoCreateDto dto);

        Task<List<SelectListItem>> ObtenerConceptosServicioSelect();

        Task<ConceptoServicioCostoEditViewModel> ObtenerConceptoServicioCostoEdit(int id);
        Task EditarConceptoServicioCosto(ConceptoServicioCostoEditDto dto);

        Task<ConceptoServicioCostoDeleteViewModel> ObtenerConceptoServicioCostoDelete(int id);

        Task EliminarConceptoServicioCosto(int id);

        Task<SolicitudMantenimientoEditViewModel> ObtenerSolicitudMantenimientoEdit(int id);


        //transferencia de unidad vehicular

        Task<List<TransferenciaUnidadViewModel>> ObtenerTransferencias();

        Task<TransferenciaUnidadCreateViewModel> ObtenerTransferenciaCreate();

        Task<TransferenciaUnidadDetalleViewModel> ObtenerTransferenciaDetalle(int id);

        Task CrearTransferenciaUnidad(TransferenciaUnidadCreateDto dto, IFormFile? documento);




        // Acciones de transferencia
        Task AutorizarTransferencia(TransferenciaUnidadAutorizarDto dto, IFormFile? documento);

        Task RechazarTransferencia(TransferenciaUnidadRechazarDto dto);

        Task RecibirTransferencia(TransferenciaUnidadRecibirDto dto, IFormFile? documento);

        Task CancelarTransferencia(TransferenciaUnidadCancelarDto dto);

        Task EntregarTransferencia(TransferenciaUnidadEntregarDto dto, IFormFile documento);

        Task<TransferenciaUnidadEntregarViewModel> ObtenerTransferenciaParaEntrega(int transferenciaId);

        Task<TransferenciaUnidadRecepcionarViewModel> ObtenerRecepcionTransferencia(int transferenciaUnidadId);

        Task RecepcionarTransferencia(TransferenciaUnidadRecepcionarDto dto, IFormFile documento);









        // DSP
        Task<DSPViewModel> ObtenerDSP(int solicitudId);
        Task<IEnumerable<SelectListItem>> ObtenerDSPDisponibles(int areaId);
        Task<ProcesarDSPResultadoDto> ProcesarDSP(DSPDto dto);



        //mantenimiento
        Task IngresarSolicitudATaller(int solicitudId);
        Task<MantenimientoCreateViewModel?> ObtenerSolicitudParaIngresoTaller(int solicitudId);

        Task<MantenimientoEditViewModel> ObtenerMantenimientoEditar(int solicitudId);

        Task EditarMantenimiento(MantenimientoEditDto dto);


        Task FinalizarMantenimiento(int mantenimientoId, List<MantenimientoDetalleDto> servicios);


        // Validacion de servicios historicos
        Task<List<ConfiguracionValidacionTecnicaDto>> ObtenerConfiguracionValidacion(List<int> conceptos);
        Task<ResultadoOperacionDto> GuardarConfiguracion(ConfiguracionValidacionTecnicaViewModel vm);

        Task<List<SelectListItem>> ObtenerConceptosPorTipo(int tipoCatalogoServicioId);

        Task<List<ConfiguracionValidacionTecnicaListDto>> ObtenerConfiguracionesValidacion();

        Task<ResultadoOperacionDto> CrearConfiguracion(ConfiguracionValidacionTecnicaCreateDto dto);

        Task<ResultadoValidacionHistoricaDto> ValidarServiciosHistoricos(int unidadVehicularId, List<int> conceptos, int tipoMantenimientoId, int? solicitudExcluirId = null);


        //FACTURACION

        Task<FacturaMantenimientoViewModel> PrepararVistaAsync(int mantenimientoId);
        //Task RegistrarFacturaAsync(FacturaMantenimientoDto dto, IFormFile xml, IFormFile pdf);
        //Task RegistrarFacturaAsync(FacturaMantenimientoCreateDto dto, IFormFile xml, IFormFile pdf);

        Task CruzarPresupuestoAsync(int mantenimientoId);
        //Task<FacturaMantenimientoDetalleDto> ObtenerFacturaAsync(int facturaId);
        Task<FacturaMantenimientoDto> ObtenerFacturaAsync(int facturaId);
        Task<List<FacturaMantenimientoIndexDto>> ObtenerFacturasAsync();

        

        Task ValidarFacturaAsync(FacturaParseadaDto factura, int mantenimientoId);




        Task<ValidacionSatDto> RegistrarFacturaAsync(FacturaMantenimientoCreateDto dto, IFormFile xml, IFormFile pdf);

        //SAT
        public interface IValidacionSatService { Task<ValidacionSatDto> ValidarAsync(string uuid, string rfcEmisor, string rfcReceptor, decimal total); }



        
        Task<List<RecursoDto>> ObtenerRecursosActivosAsync();

        Task<List<BancoDto>> ObtenerBancosActivosAsync();

        Task<PaginacionDto<TallerDto>> ObtenerTalleresAsync(int pagina = 1,int registrosPorPagina = 10,string? busqueda = null,bool? activo = null);

        Task<List<FianzaDto>> ObtenerFianzasActivasAsync();

        Task<List<ObjetivoMantenimientoDto>>ObtenerObjetivosMantenimientoActivosAsync();


        Task<ResultadoOperacion> CrearTallerAsync(TallerCreateDto dto);

        Task<ResultadoOperacion> ActualizarTallerAsync(TallerEditDto dto);


        Task<TallerEditarDto?> ObtenerTallerParaEditarAsync(int tallerId);



        Task<ResultadoOperacion> ActualizarConfiguracionPresupuestalAsync(TallerConfiguracionPresupuestalEditDto dto);


        Task<ResultadoOperacion> CrearConfiguracionPresupuestalAsync(TallerConfiguracionPresupuestalCreateDto dto);

        Task<List<TallerConfiguracionPresupuestalDto>> ObtenerConfiguracionesPresupuestalesAsync(string? busqueda = null, bool? activo = null);


        Task<TallerConfiguracionPresupuestalViewModel?> ObtenerConfiguracionPresupuestalParaEditarAsync(int id);




        ////
        Task<List<TallerControlPresupuestalDto>> ObtenerControlesPresupuestalesAsync(string? busqueda = null, short? ejercicio = null, bool? activo = null);

        Task<List<TallerConfiguracionPresupuestalSelectDto>> ObtenerConfiguracionesPresupuestalesActivasAsync();

        Task<TallerControlPresupuestalEditViewModel?> ObtenerControlPresupuestalParaEditarAsync(int id);

        Task<ResultadoOperacion> CrearControlPresupuestalAsync(TallerControlPresupuestalCreateDto dto);


        Task<ResultadoOperacion> ActualizarControlPresupuestalAsync(TallerControlPresupuestalEditDto dto);


        Task<List<TallerConfiguracionDto>> ObtenerConfiguracionesTallerAsync();

        Task<TallerConfiguracionCreateViewModel> CargarCatalogosTallerConfiguracionAsync(TallerConfiguracionCreateViewModel model);

        Task CargarConfiguracionesPresupuestalesParaEditarAsync(TallerConfiguracionEditViewModel model);

        Task<BaseResponse> CrearTallerConfiguracionAsync(TallerConfiguracionCreateDto dto, ClaimsPrincipal usuario);

        Task<BaseResponse> EditarTallerConfiguracionAsync(TallerConfiguracionEditDto dto);



        Task<TallerConfiguracionEditViewModel?> ObtenerTallerConfiguracionParaEditarAsync(int tallerId, int configuracionId);


        //firmantes
        Task<List<FirmanteDto>> ObtenerTodosAsync(int? areaId = null);
        Task<FirmanteDto?> ObtenerPorIdAsync(int firmanteId);
        Task<bool> GuardarAsync(FirmanteDto dto);
        Task<bool> CambiarEstatusAsync(int firmanteId);
        Task<bool> EliminarAsync(int firmanteId);

        Task<bool> GuardarFirmanteAsync(FirmanteDto dto);





        //reportes
        //Task<byte[]> GenerarOficioSolicitudPdfAsync(int solicitudMantenimientoId);
        Task<byte[]> GenerarDictamenTecnicoPdfAsync(int solicitudId);




        Task<int> ObtenerUltimoKilometrajeUnidadAsync(int unidadVehicularId);

        Task<List<SelectListItem>> ObtenerConfiguracionesPorTaller(int tallerId);



        Task<FacturaIndexViewModel> ObtenerDashboardFacturacionAsync(
       string? filtroUnidad = null,
       string? filtroTaller = null,
       string? filtroArea = null,
       DateTime? fechaDesde = null,
       DateTime? fechaHasta = null,
       bool esAdministrador = false,
       bool esAreaOperativa = false,
       string areaUsuario = "");




        Task<byte[]> GenerarOficioSolicitudWordAsync(int solicitudMantenimientoId);
        Task<byte[]> GenerarDictamenTecnicoWordAsync(int solicitudId);




        // Marca

        Task<IEnumerable<MarcaDto>> ObtenerMarcasAsync();
        
        Task<MarcaCreateUpdateDto?> ObtenerMarcaPorIdParaEditarAsync(int id);
        Task CrearMarcaAsync(MarcaCreateUpdateDto dto);
        Task ActualizarMarcaAsync(MarcaCreateUpdateDto dto);
        Task CambiarEstadoMarcaAsync(int id);

        Task EliminarMarcaAsync(int id);



        // Modelo
        Task<IEnumerable<ModeloDto>> ObtenerModelosAsync();
        Task<ModeloIndexViewModel> ObtenerModeloIndexViewModelAsync();

        Task EliminarModeloAsync(int modeloId);



        Task<ModeloCreateUpdateDto?> ObtenerModeloPorIdParaEditarAsync(int id);
        Task CrearModeloAsync(ModeloCreateUpdateDto dto);
        Task ActualizarModeloAsync(ModeloCreateUpdateDto dto);
        Task CambiarEstadoModeloAsync(int id);
        Task<IEnumerable<SelectListItem>> ObtenerMarcasSelectListAsync();



        //anio
        Task<IEnumerable<AnioDto>> ObtenerAniosAsync();
        Task CrearAnioAsync(AnioDto dto);
        Task ActualizarAnioAsync(AnioDto dto);
        Task EliminarAnioAsync(int anioId);




        //transmision
        Task<IEnumerable<TransmisionDto>> ObtenerTransmisionesAsync();
        Task CrearTransmisionAsync(TransmisionDto dto);
        Task ActualizarTransmisionAsync(TransmisionDto dto);
        Task EliminarTransmisionAsync(int transmisionId);




        //cilindro
        Task<IEnumerable<CilindroDto>> ObtenerCilindrosAsync();
        Task CrearCilindroAsync(CilindroDto dto);
        Task ActualizarCilindroAsync(CilindroDto dto);
        Task EliminarCilindroAsync(int cilindroId);




        //color
        Task<IEnumerable<ColorDto>> ObtenerColoresAsync();
        Task CrearColorAsync(ColorDto dto);
        Task ActualizarColorAsync(ColorDto dto);
        Task EliminarColorAsync(int colorId);



        //area
        Task<IEnumerable<AreaDto>> ObtenerAreasAsync();
        Task CrearAreaAsync(AreaDto dto);
        Task ActualizarAreaAsync(AreaDto dto);
        Task EliminarAreaAsync(int areaId);



        //municipio
        Task<IEnumerable<MunicipioDto>> ObtenerMunicipiosAsync();
        Task CrearMunicipioAsync(MunicipioDto dto);
        Task ActualizarMunicipioAsync(MunicipioDto dto);
        Task EliminarMunicipioAsync(int municipioId);

        Task<ContextoPermisosUsuario> ObtenerContextoPermisosUsuarioAsync(Guid? usuarioId);

    }


}
