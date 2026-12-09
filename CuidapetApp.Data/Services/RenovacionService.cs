using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CuidapetApp.Data.Services
{
    public class RenovacionService : IRenovacionService
    {
        #region Mensajes
        public const string EnlaceInexistente =
            "Este enlace de renovación no es válido. Verifique que lo abrió completo desde el mensaje de WhatsApp.";
        public const string EnlaceUsado =
            "Este enlace de renovación ya fue utilizado y el pedido ya está registrado.";
        public const string EnlaceVencido =
            "Este enlace corresponde a una reposición anterior que ya fue renovada.";
        public const string SuscripcionCancelada =
            "La suscripción de este tratamiento fue cancelada, por lo que no se puede renovar desde este enlace.";
        public const string SuscripcionPausada =
            "Su veterinario pausó este tratamiento, por lo que no se puede renovar desde este enlace por ahora.";
        public const string RecetaNoActiva =
            "La receta de este tratamiento ya no está activa. Su veterinario debe evaluarla antes de un nuevo pedido.";
        public const string ClinicaInactiva =
            "La clínica no está recibiendo pedidos en línea en este momento.";
        public const string PagoNoCompletado =
            "El pago no se completó. No se realizó ningún cargo a su pedido; puede intentarlo nuevamente.";
        public const string SesionPagoInexistente =
            "No encontramos la transacción de pago. Abra nuevamente el enlace de renovación que recibió por WhatsApp.";
        #endregion

        private readonly ISuscripcionRepository _suscripcionRepository;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPasarelaPago _pasarela;
        private readonly IWhatsAppSender _whatsApp;
        private readonly IFechaActual _fecha;
        private readonly AppSettings _settings;
        private readonly ILogger<RenovacionService> _logger;

        public RenovacionService(ISuscripcionRepository suscripcionRepository, IPedidoRepository pedidoRepository,
            IPasarelaPago pasarela, IWhatsAppSender whatsApp, IFechaActual fecha, IOptions<AppSettings> settings,
            ILogger<RenovacionService> logger)
        {
            _suscripcionRepository = suscripcionRepository;
            _pedidoRepository = pedidoRepository;
            _pasarela = pasarela;
            _whatsApp = whatsApp;
            _fecha = fecha;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<RenovacionResumenDto> GetResumenAsync(string token)
        {
            var enlace = await BuscarEnlaceAsync(token);
            if (enlace is null) return RenovacionResumenDto.NoDisponible(EnlaceInexistente);

            var suscripcion = enlace.Suscripcion!;
            var mascota = suscripcion.Mascota!;
            var tutor = mascota.Tutor!;
            var clinica = tutor.Clinica;

            var motivo = MotivoNoDisponible(enlace);
            if (motivo is not null) return RenovacionResumenDto.NoDisponible(motivo, clinica);

            var hoy = _fecha.Hoy;
            return new RenovacionResumenDto
            {
                Disponible = true,
                Token = enlace.Token,
                TutorNombre = tutor.Nombre,
                MascotaNombre = mascota.Nombre,
                Tratamiento = suscripcion.Tratamiento,
                Producto = suscripcion.Producto,
                Dosis = suscripcion.Dosis,
                Precio = suscripcion.Precio,
                FechaReposicion = suscripcion.FechaReposicion,
                ClinicaNombre = clinica?.Nombre ?? string.Empty,
                ClinicaTelefono = clinica?.Telefono,
                ClinicaDireccion = clinica?.Direccion,
                FechaEntregaMinima = hoy.AddDays(1),
                FechaEntregaMaxima = hoy.AddDays(_settings.DiasMaximosProgramarEntrega)
            };
        }

        public async Task<RenovacionResponseDto> IniciarPagoAsync(RenovacionEntregaRequestDto dto, string urlRetorno, string urlCancelar)
        {
            await CandadoTratamientos.Escritura.WaitAsync();
            try
            {
                var enlace = await BuscarEnlaceAsync(dto.Token);
                if (enlace is null) return RenovacionResponseDto.NoDisponible(EnlaceInexistente);

                var motivo = MotivoNoDisponible(enlace);
                if (motivo is not null) return ConContactoClinica(RenovacionResponseDto.NoDisponible(motivo), enlace.Suscripcion?.Mascota?.Tutor?.Clinica);

                var errores = Validate(dto, out var direccion);
                if (errores.Count > 0) return RenovacionResponseDto.Invalid(errores);

                var suscripcion = enlace.Suscripcion!;
                var mascota = suscripcion.Mascota!;
                var tutor = mascota.Tutor!;
                var clinica = tutor.Clinica!;

                // Si el tutor reintenta (pago rechazado o abandonado) se reutiliza el mismo pedido pendiente.
                var pedido = await _pedidoRepository.GetPendienteByEnlaceAsync(enlace.Id);
                if (pedido is null)
                {
                    pedido = new Pedido
                    {
                        Numero = $"CP-{await _pedidoRepository.CountAsync() + 1:D6}",
                        ClinicaId = clinica.Id,
                        SuscripcionId = suscripcion.Id,
                        EnlaceRenovacionId = enlace.Id,
                        Estado = EstadoPedido.PendientePago,
                        CreatedAt = DateTime.UtcNow
                    };
                    _pedidoRepository.AddPedido(pedido);
                }

                pedido.MascotaNombre = mascota.Nombre;
                pedido.TutorNombre = tutor.Nombre;
                pedido.Producto = suscripcion.Producto;
                pedido.Dosis = suscripcion.Dosis;
                pedido.Precio = suscripcion.Precio;
                pedido.TipoEntrega = dto.TipoEntrega!.Value;
                pedido.DireccionEntrega = direccion;
                pedido.FechaEntrega = dto.FechaEntrega!.Value;

                await _pedidoRepository.SaveChangesAsync();

                var sesion = _pasarela.CrearSesion(new SolicitudPago
                {
                    PedidoId = pedido.Id,
                    NumeroPedido = pedido.Numero,
                    Monto = pedido.Precio,
                    Comercio = clinica.Nombre,
                    Descripcion = $"{pedido.Producto} – {pedido.MascotaNombre}",
                    UrlRetorno = urlRetorno,
                    UrlCancelar = urlCancelar
                });

                _logger.LogInformation("Pedido {Numero} pendiente de pago; sesión {SesionId} creada en la pasarela.",
                    pedido.Numero, sesion.Id);

                return new RenovacionResponseDto
                {
                    Token = enlace.Token,
                    UrlPago = sesion.UrlPago,
                    NumeroPedido = pedido.Numero,
                    Monto = pedido.Precio
                };
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }
        }

        public async Task<RenovacionResponseDto> ConfirmarPagoAsync(string sesionId)
        {
            var sesion = _pasarela.ObtenerSesion(sesionId);
            if (sesion is null) return RenovacionResponseDto.Fail(SesionPagoInexistente);

            await CandadoTratamientos.Escritura.WaitAsync();
            try
            {
                var pedido = await _pedidoRepository.GetCompletoAsync(sesion.PedidoId);
                if (pedido is null) return RenovacionResponseDto.Fail(SesionPagoInexistente);

                // El resultado se consulta a la pasarela, nunca se toma de la URL de retorno.
                var resultado = _pasarela.ConsultarResultado(sesion.Id);
                if (resultado is null)
                    return Rechazado(pedido, PagoNoCompletado);

                // Si el tutor recarga la página de retorno, se responde con lo que ya se registró.
                var pagoRegistrado = await _pedidoRepository.GetPagoByReferenciaAsync(sesion.Id);
                if (pagoRegistrado is not null)
                {
                    return pagoRegistrado.Aprobado
                        ? Confirmado(pedido)
                        : Rechazado(pedido, pagoRegistrado.MensajeRechazo ?? PagoNoCompletado);
                }

                _pedidoRepository.AddPago(new Pago
                {
                    PedidoId = pedido.Id,
                    Monto = sesion.Monto,
                    Aprobado = resultado.Aprobado,
                    Referencia = sesion.Id,
                    CodigoAutorizacion = resultado.CodigoAutorizacion,
                    MensajeRechazo = resultado.Aprobado ? null : Recortar(resultado.Mensaje, Pago.MensajeMaxLength),
                    CreatedAt = DateTime.UtcNow
                });

                // Criterio 3: pago rechazado → el pedido NO queda pagado y el enlace sigue disponible para reintentar.
                if (!resultado.Aprobado)
                {
                    await _pedidoRepository.SaveChangesAsync();
                    _logger.LogInformation("Pago rechazado para el pedido {Numero} (sesión {SesionId}).", pedido.Numero, sesion.Id);
                    return Rechazado(pedido, $"El pago no se completó: {resultado.Mensaje} Puede intentarlo nuevamente con otra tarjeta.");
                }

                if (pedido.Estado != EstadoPedido.PendientePago)
                {
                    // Pagó dos veces el mismo pedido (por ejemplo, desde dos pestañas). Se registra el pago para conciliarlo.
                    await _pedidoRepository.SaveChangesAsync();
                    _logger.LogWarning("Pago aprobado adicional para el pedido {Numero} que ya estaba pagado (sesión {SesionId}).",
                        pedido.Numero, sesion.Id);
                    return Confirmado(pedido);
                }

                await AprobarPedidoAsync(pedido);
                return Confirmado(pedido);
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }
        }

        #region Auxiliares privados
        /// <summary>Criterio 2: pedido pagado, enlace usado, próxima reposición calculada, aviso a la clínica y confirmación al tutor.</summary>
        private async Task AprobarPedidoAsync(Pedido pedido)
        {
            var enlace = pedido.EnlaceRenovacion!;
            var suscripcion = pedido.Suscripcion!;
            var tutor = suscripcion.Mascota!.Tutor!;
            var hoy = _fecha.Hoy;

            pedido.Estado = EstadoPedido.Pagado;
            pedido.PagadoAt = DateTime.UtcNow;
            enlace.UsadoAt = DateTime.UtcNow;

            // RF-06: la próxima reposición se cuenta desde la fecha que tocaba (o desde hoy si renovó con atraso).
            var desde = suscripcion.FechaReposicion > hoy ? suscripcion.FechaReposicion : hoy;
            suscripcion.FechaReposicion = desde.AddDays(suscripcion.FrecuenciaDias);
            suscripcion.RenovacionPendiente = false;

            var entrega = DescribirEntrega(pedido);

            // RF-05: el pedido aparece en el panel de la clínica para su despacho.
            _pedidoRepository.AddNotificacion(new NotificacionClinica
            {
                ClinicaId = pedido.ClinicaId,
                SuscripcionId = suscripcion.Id,
                PedidoId = pedido.Id,
                Tipo = TipoNotificacionClinica.PedidoPagado,
                Mensaje = $"Pedido {pedido.Numero} pagado por {pedido.TutorNombre}: {pedido.Producto} para {pedido.MascotaNombre}. {entrega}.",
                CreatedAt = DateTime.UtcNow
            });

            await _pedidoRepository.SaveChangesAsync();

            _logger.LogInformation("Pedido {Numero} pagado. Próxima reposición de la suscripción {SuscripcionId}: {Fecha}.",
                pedido.Numero, suscripcion.Id, suscripcion.FechaReposicion);

            // RF-05: confirmación por WhatsApp con número de pedido y fecha de entrega o retiro.
            var texto =
                $"¡Pago aprobado! Su pedido {pedido.Numero} de {pedido.Producto} para {pedido.MascotaNombre} " +
                $"por {FormatoLocal.Moneda(pedido.Precio)} fue confirmado. {entrega}. " +
                $"Le recordaremos la próxima reposición, prevista para el {FormatoLocal.Fecha(suscripcion.FechaReposicion)}. " +
                $"— {tutor.Clinica?.Nombre}";

            await _whatsApp.EnviarAsync(tutor.TelefonoWhatsApp, texto, tutor.ClinicaId);
        }

        private async Task<EnlaceRenovacion?> BuscarEnlaceAsync(string? token)
        {
            token = token?.Trim();
            if (string.IsNullOrEmpty(token) || token.Length > EnlaceRenovacion.TokenMaxLength) return null;

            var enlace = await _suscripcionRepository.GetEnlaceByTokenAsync(token);
            return enlace?.Suscripcion?.Mascota?.Tutor is null ? null : enlace;
        }

        /// <summary>Criterio 5 y reglas de negocio: un enlace solo se usa una vez y solo con receta activa.</summary>
        private string? MotivoNoDisponible(EnlaceRenovacion enlace)
        {
            var suscripcion = enlace.Suscripcion!;
            var clinica = suscripcion.Mascota!.Tutor!.Clinica;

            if (enlace.Usado) return EnlaceUsado;
            // HU-003 RF-07: los enlaces de una suscripción pausada o cancelada no permiten compras.
            if (suscripcion.Estado == EstadoSuscripcion.Cancelada) return SuscripcionCancelada;
            if (suscripcion.Estado == EstadoSuscripcion.Pausada) return SuscripcionPausada;
            if (!suscripcion.Vigente(_fecha.Ahora)) return RecetaNoActiva;
            if (enlace.FechaReposicion != suscripcion.FechaReposicion) return EnlaceVencido;
            if (clinica is null || !clinica.Activa) return ClinicaInactiva;
            return null;
        }

        private Dictionary<string, string> Validate(RenovacionEntregaRequestDto dto, out string? direccion)
        {
            var errores = new Dictionary<string, string>();
            var hoy = _fecha.Hoy;
            direccion = TextoBusqueda.LimpiarEspacios(dto.DireccionEntrega);
            if (direccion.Length == 0) direccion = null;

            if (dto.TipoEntrega is not { } tipo || !Enum.IsDefined(tipo))
                errores[nameof(dto.TipoEntrega)] = "Elija si desea recibirlo a domicilio o retirarlo en la clínica.";
            else if (tipo == TipoEntrega.Domicilio && direccion is null)
                errores[nameof(dto.DireccionEntrega)] = "Escriba la dirección donde desea recibir el tratamiento.";
            else if (tipo == TipoEntrega.RetiroClinica)
                direccion = null;

            if (direccion is not null && direccion.Length > Pedido.DireccionMaxLength)
                errores[nameof(dto.DireccionEntrega)] = $"La dirección no puede superar los {Pedido.DireccionMaxLength} caracteres.";

            if (dto.FechaEntrega is not { } fecha)
                errores[nameof(dto.FechaEntrega)] = "Elija la fecha deseada.";
            else if (fecha <= hoy)
                errores[nameof(dto.FechaEntrega)] = "La fecha debe ser a partir de mañana.";
            else if (fecha > hoy.AddDays(_settings.DiasMaximosProgramarEntrega))
                errores[nameof(dto.FechaEntrega)] = $"La fecha no puede ser más de {_settings.DiasMaximosProgramarEntrega} días después de hoy.";

            return errores;
        }

        private static string DescribirEntrega(Pedido pedido) => pedido.TipoEntrega == TipoEntrega.Domicilio
            ? $"Entrega a domicilio el {FormatoLocal.Fecha(pedido.FechaEntrega)} en {pedido.DireccionEntrega}"
            : $"Retiro en la clínica el {FormatoLocal.Fecha(pedido.FechaEntrega)}";

        private static RenovacionResponseDto Confirmado(Pedido pedido)
        {
            var respuesta = new RenovacionResponseDto
            {
                Token = pedido.EnlaceRenovacion?.Token,
                NumeroPedido = pedido.Numero,
                MascotaNombre = pedido.MascotaNombre,
                Producto = pedido.Producto,
                Monto = pedido.Precio,
                TipoEntrega = pedido.TipoEntrega,
                DireccionEntrega = pedido.DireccionEntrega,
                FechaEntrega = pedido.FechaEntrega,
                ProximaReposicion = pedido.Suscripcion?.FechaReposicion
            };
            return ConContactoClinica(respuesta, pedido.Suscripcion?.Mascota?.Tutor?.Clinica);
        }

        private static RenovacionResponseDto Rechazado(Pedido pedido, string mensaje)
        {
            var respuesta = new RenovacionResponseDto
            {
                HasError = true,
                PagoRechazado = true,
                Error = mensaje,
                Token = pedido.EnlaceRenovacion?.Token,
                NumeroPedido = pedido.Numero,
                Monto = pedido.Precio
            };
            return ConContactoClinica(respuesta, pedido.Suscripcion?.Mascota?.Tutor?.Clinica);
        }

        private static RenovacionResponseDto ConContactoClinica(RenovacionResponseDto respuesta, Clinica? clinica)
        {
            respuesta.ClinicaNombre = clinica?.Nombre;
            respuesta.ClinicaTelefono = clinica?.Telefono;
            respuesta.ClinicaDireccion = clinica?.Direccion;
            return respuesta;
        }

        private static string? Recortar(string? texto, int maximo) =>
            texto is null || texto.Length <= maximo ? texto : texto[..maximo];
        #endregion
    }
}
