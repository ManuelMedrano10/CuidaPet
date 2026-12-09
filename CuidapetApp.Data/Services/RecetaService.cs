using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class RecetaService : IRecetaService
    {
        #region Mensajes
        public const string SinClinica = "Su usuario no está asociado a una clínica. Inicie sesión nuevamente.";
        public const string SoloVeterinario = "Solo un médico veterinario puede registrar recetas o pausar y reanudar suscripciones.";
        public const string SinPermisoCancelar = "Solo un médico veterinario o el administrador de la clínica pueden cancelar una suscripción.";
        public const string MascotaNoRegistrada =
            "La mascota no está registrada en la clínica. Primero registre la mascota (desde el perfil de su tutor) y luego su receta.";
        public const string SuscripcionNoExiste = "La suscripción no existe o no pertenece a su clínica.";

        private const decimal DosisMaxima = 1000m;
        private const decimal CantidadMaxima = 10000m;
        private const int DuracionMaximaDias = 3650;
        private const decimal PrecioMaximo = 1_000_000m;
        private const int DiasAtrasMaximoInicio = 365;
        private const int DiasAdelanteMaximoInicio = 90;
        #endregion

        private readonly IRecetaRepository _recetaRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IFechaActual _fecha;
        private readonly ILogger<RecetaService> _logger;

        public RecetaService(IRecetaRepository recetaRepository, ICurrentUser currentUser, IFechaActual fecha,
            ILogger<RecetaService> logger)
        {
            _recetaRepository = recetaRepository;
            _currentUser = currentUser;
            _fecha = fecha;
            _logger = logger;
        }

        public async Task<List<MascotaRecetasListItemDto>> GetMascotasAsync(string? texto)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return [];

            var mascotas = await _recetaRepository.ListMascotasAsync(clinicaId);

            var buscado = TextoBusqueda.Normalizar(texto);
            if (buscado.Length > 0)
            {
                mascotas = mascotas
                    .Where(m => TextoBusqueda.Normalizar(m.Nombre).Contains(buscado)
                                || TextoBusqueda.Normalizar(m.Tutor?.Nombre).Contains(buscado))
                    .ToList();
            }

            return mascotas
                .OrderBy(m => m.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(m => m.Tutor?.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .Select(MascotaRecetasListItemDto.FromMascota)
                .ToList();
        }

        public async Task<RecetasMascotaDto?> GetRecetasDeMascotaAsync(int mascotaId)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return null;

            var mascota = await _recetaRepository.GetMascotaConRecetasAsync(clinicaId, mascotaId);
            return mascota is null ? null : RecetasMascotaDto.FromMascota(mascota);
        }

        public async Task<MascotaRecetasListItemDto?> GetMascotaAsync(int mascotaId)
        {
            if (_currentUser.ClinicaId is not int clinicaId || mascotaId <= 0) return null;

            var mascota = await _recetaRepository.GetMascotaAsync(clinicaId, mascotaId);
            return mascota is null ? null : MascotaRecetasListItemDto.FromMascota(mascota);
        }

        public async Task<RecetaResponseDto> CreateAsync(RecetaRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId || _currentUser.UserId is not int userId)
                return RecetaResponseDto.Fail(SinClinica);

            // Regla de negocio: solo un médico veterinario puede registrar recetas.
            if (_currentUser.Role != UserRole.Veterinario) return RecetaResponseDto.Fail(SoloVeterinario);

            // Criterio 3: la mascota debe existir (y ser de esta clínica).
            var mascota = dto.MascotaId > 0 ? await _recetaRepository.GetMascotaAsync(clinicaId, dto.MascotaId) : null;
            if (mascota is null)
                return new RecetaResponseDto { HasError = true, MascotaNoRegistrada = true, Error = MascotaNoRegistrada };

            // Criterio 2: se indica qué falta y no se crea nada.
            var hoy = _fecha.Hoy;
            var errores = Validate(dto, hoy, out var datos);
            if (errores.Count > 0) return RecetaResponseDto.Invalid(errores);

            await CandadoTratamientos.Escritura.WaitAsync();
            try
            {
                // Regla de negocio: cada suscripción corresponde a un solo tratamiento de la mascota.
                var producto = TextoBusqueda.Normalizar(datos.Producto);
                var vigentes = await _recetaRepository.ListSuscripcionesVigentesAsync(mascota.Id);
                if (vigentes.Any(s => TextoBusqueda.Normalizar(s.Producto) == producto))
                {
                    return RecetaResponseDto.Invalid(new Dictionary<string, string>
                    {
                        [nameof(RecetaRequestDto.Producto)] =
                            $"{mascota.Nombre} ya tiene una suscripción activa o pausada de este producto. " +
                            "Cancélela antes de registrar una receta nueva."
                    });
                }

                var ahora = DateTime.UtcNow;
                var receta = new Receta
                {
                    MascotaId = mascota.Id,
                    VeterinarioId = userId, // RF-02
                    Tratamiento = datos.Tratamiento,
                    Producto = datos.Producto,
                    DosisCantidad = datos.DosisCantidad,
                    Unidad = datos.Unidad,
                    FrecuenciaHoras = datos.FrecuenciaHoras,
                    CantidadPorEntrega = datos.CantidadPorEntrega,
                    DuracionDias = datos.DuracionDias,
                    FechaInicio = datos.FechaInicio,
                    DiasPorEntrega = datos.DiasPorEntrega,
                    PrimeraReposicion = datos.PrimeraReposicion,
                    PrecioPorEntrega = datos.PrecioPorEntrega,
                    Indicaciones = datos.Indicaciones,
                    CreatedAt = ahora,
                    CreatedByUserId = userId
                };

                // RF-03: la suscripción nace activa con la primera fecha de reposición (RF-04).
                var suscripcion = new Suscripcion
                {
                    MascotaId = mascota.Id,
                    Receta = receta,
                    Tratamiento = datos.Tratamiento,
                    Producto = datos.Producto,
                    Dosis = PosologiaReceta.TextoDosis(datos.DosisCantidad, datos.Unidad, datos.FrecuenciaHoras),
                    Precio = datos.PrecioPorEntrega,
                    FrecuenciaDias = datos.DiasPorEntrega,
                    FechaReposicion = datos.PrimeraReposicion,
                    FechaInicio = datos.FechaInicio.ToDateTime(TimeOnly.MinValue),
                    FechaFin = receta.FechaFin.ToDateTime(TimeOnly.MinValue),
                    Estado = EstadoSuscripcion.Activa,
                    CreatedAt = ahora,
                    Cambios =
                    [
                        new CambioSuscripcion { Accion = AccionSuscripcion.Creada, UserId = userId, Fecha = ahora }
                    ]
                };

                _recetaRepository.AddReceta(receta);
                _recetaRepository.AddSuscripcion(suscripcion);
                await _recetaRepository.SaveChangesAsync();

                _logger.LogInformation(
                    "Receta {RecetaId} registrada por el veterinario {UserId} para la mascota {MascotaId}; suscripción {SuscripcionId} activa, primera reposición {Fecha}.",
                    receta.Id, userId, mascota.Id, suscripcion.Id, datos.PrimeraReposicion);

                return new RecetaResponseDto
                {
                    MascotaId = mascota.Id,
                    SuscripcionId = suscripcion.Id,
                    PrimeraReposicion = datos.PrimeraReposicion,
                    Message = $"Receta registrada y suscripción activa. Cada entrega alcanza para {datos.DiasPorEntrega} días; " +
                              $"la primera reposición de {mascota.Nombre} será el {datos.PrimeraReposicion:dd/MM/yyyy}."
                };
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }
        }

        public Task<RecetaResponseDto> PausarAsync(int suscripcionId, string? motivo) =>
            CambiarEstadoAsync(suscripcionId, motivo, AccionSuscripcion.Pausada);

        public Task<RecetaResponseDto> ReanudarAsync(int suscripcionId) =>
            CambiarEstadoAsync(suscripcionId, null, AccionSuscripcion.Reanudada);

        public Task<RecetaResponseDto> CancelarAsync(int suscripcionId, string? motivo) =>
            CambiarEstadoAsync(suscripcionId, motivo, AccionSuscripcion.Cancelada);

        #region Auxiliares privados
        private async Task<RecetaResponseDto> CambiarEstadoAsync(int suscripcionId, string? motivo, AccionSuscripcion accion)
        {
            if (_currentUser.ClinicaId is not int clinicaId || _currentUser.UserId is not int userId)
                return RecetaResponseDto.Fail(SinClinica);

            var rol = _currentUser.Role;
            if (accion == AccionSuscripcion.Cancelada)
            {
                if (rol is not (UserRole.Veterinario or UserRole.Administrador)) return RecetaResponseDto.Fail(SinPermisoCancelar);
            }
            else if (rol != UserRole.Veterinario)
            {
                return RecetaResponseDto.Fail(SoloVeterinario);
            }

            motivo = TextoBusqueda.LimpiarEspacios(motivo);
            if (motivo.Length > CambioSuscripcion.MotivoMaxLength)
                return RecetaResponseDto.Fail($"El motivo no puede superar los {CambioSuscripcion.MotivoMaxLength} caracteres.");

            await CandadoTratamientos.Escritura.WaitAsync();
            try
            {
                var suscripcion = await _recetaRepository.GetSuscripcionAsync(clinicaId, suscripcionId);
                if (suscripcion is null) return RecetaResponseDto.Fail(SuscripcionNoExiste);

                var mascota = suscripcion.Mascota!.Nombre;
                string mensaje;

                switch (accion)
                {
                    case AccionSuscripcion.Pausada:
                        // Criterio 4: deja de recibir recordatorios y sus enlaces quedan sin efecto (RF-07).
                        if (suscripcion.Estado != EstadoSuscripcion.Activa)
                            return RecetaResponseDto.Fail("Solo se puede pausar una suscripción activa.");
                        suscripcion.Estado = EstadoSuscripcion.Pausada;
                        mensaje = $"Suscripción de «{suscripcion.Tratamiento}» de {mascota} pausada. " +
                                  "No se enviarán recordatorios y sus enlaces de renovación quedan sin efecto.";
                        break;

                    case AccionSuscripcion.Reanudada:
                        if (suscripcion.Estado != EstadoSuscripcion.Pausada)
                            return RecetaResponseDto.Fail("Solo se puede reanudar una suscripción pausada.");
                        suscripcion.Estado = EstadoSuscripcion.Activa;
                        if (suscripcion.FechaReposicion < _fecha.Hoy) suscripcion.FechaReposicion = _fecha.Hoy;
                        mensaje = $"Suscripción de «{suscripcion.Tratamiento}» de {mascota} reanudada. " +
                                  $"Próxima reposición: {suscripcion.FechaReposicion:dd/MM/yyyy}.";
                        break;

                    default:
                        // Criterio 5: desde activa o pausada; es definitiva e impide nuevas compras (RF-07).
                        if (suscripcion.Estado == EstadoSuscripcion.Cancelada)
                            return RecetaResponseDto.Fail("La suscripción ya está cancelada.");
                        suscripcion.Estado = EstadoSuscripcion.Cancelada;
                        mensaje = $"Suscripción de «{suscripcion.Tratamiento}» de {mascota} cancelada. " +
                                  "Sus enlaces de renovación ya no permiten compras.";
                        break;
                }

                // Regla de negocio: todo cambio guarda la fecha y el usuario.
                var ahora = DateTime.UtcNow;
                suscripcion.UpdatedAt = ahora;
                suscripcion.UpdatedByUserId = userId;
                if (suscripcion.Receta is not null)
                {
                    suscripcion.Receta.UpdatedAt = ahora;
                    suscripcion.Receta.UpdatedByUserId = userId;
                }

                _recetaRepository.AddCambio(new CambioSuscripcion
                {
                    SuscripcionId = suscripcion.Id,
                    Accion = accion,
                    UserId = userId,
                    Fecha = ahora,
                    Motivo = motivo.Length == 0 ? null : motivo
                });

                await _recetaRepository.SaveChangesAsync();

                _logger.LogInformation("Suscripción {SuscripcionId}: {Accion} por el usuario {UserId}.", suscripcion.Id, accion, userId);

                return new RecetaResponseDto
                {
                    MascotaId = suscripcion.MascotaId,
                    SuscripcionId = suscripcion.Id,
                    Message = mensaje
                };
            }
            finally
            {
                CandadoTratamientos.Escritura.Release();
            }
        }

        private sealed class DatosReceta
        {
            public string Tratamiento { get; set; } = string.Empty;
            public string Producto { get; set; } = string.Empty;
            public decimal DosisCantidad { get; set; }
            public string Unidad { get; set; } = string.Empty;
            public int FrecuenciaHoras { get; set; }
            public decimal CantidadPorEntrega { get; set; }
            public int DuracionDias { get; set; }
            public DateOnly FechaInicio { get; set; }
            public decimal PrecioPorEntrega { get; set; }
            public string? Indicaciones { get; set; }
            public int DiasPorEntrega { get; set; }
            public DateOnly PrimeraReposicion { get; set; }
        }

        private static Dictionary<string, string> Validate(RecetaRequestDto dto, DateOnly hoy, out DatosReceta datos)
        {
            var errores = new Dictionary<string, string>();

            var producto = TextoBusqueda.LimpiarEspacios(dto.Producto);
            var tratamiento = TextoBusqueda.LimpiarEspacios(dto.Tratamiento);
            var unidad = TextoBusqueda.LimpiarEspacios(dto.Unidad).ToLowerInvariant();
            var indicaciones = TextoBusqueda.LimpiarEspacios(dto.Indicaciones);

            datos = new DatosReceta
            {
                Producto = producto,
                Tratamiento = tratamiento.Length == 0 ? producto : tratamiento,
                Unidad = unidad,
                Indicaciones = indicaciones.Length == 0 ? null : indicaciones
            };

            if (producto.Length == 0)
                errores[nameof(dto.Producto)] = "Falta el producto.";
            else if (producto.Length > Receta.ProductoMaxLength)
                errores[nameof(dto.Producto)] = $"El producto no puede superar los {Receta.ProductoMaxLength} caracteres.";

            if (tratamiento.Length > Receta.TratamientoMaxLength)
                errores[nameof(dto.Tratamiento)] = $"El nombre del tratamiento no puede superar los {Receta.TratamientoMaxLength} caracteres.";

            if (dto.DosisCantidad is not { } dosis)
                errores[nameof(dto.DosisCantidad)] = "Falta la dosis.";
            else if (dosis <= 0 || dosis > DosisMaxima)
                errores[nameof(dto.DosisCantidad)] = $"La dosis debe ser mayor que 0 y menor o igual que {DosisMaxima:0}.";
            else
                datos.DosisCantidad = dosis;

            if (unidad.Length == 0)
                errores[nameof(dto.Unidad)] = "Falta la unidad de la dosis.";
            else if (!PosologiaReceta.Unidades.ContainsKey(unidad))
                errores[nameof(dto.Unidad)] = "Elija una unidad de la lista.";

            if (dto.FrecuenciaHoras is not { } frecuencia)
                errores[nameof(dto.FrecuenciaHoras)] = "Falta la frecuencia.";
            else if (!PosologiaReceta.FrecuenciaValida(frecuencia))
                errores[nameof(dto.FrecuenciaHoras)] = "Elija una frecuencia de la lista.";
            else
                datos.FrecuenciaHoras = frecuencia;

            if (dto.CantidadPorEntrega is not { } cantidad)
                errores[nameof(dto.CantidadPorEntrega)] = "Falta la cantidad por entrega.";
            else if (cantidad <= 0 || cantidad > CantidadMaxima)
                errores[nameof(dto.CantidadPorEntrega)] = $"La cantidad por entrega debe ser mayor que 0 y menor o igual que {CantidadMaxima:0}.";
            else
                datos.CantidadPorEntrega = cantidad;

            if (dto.DuracionDias is not { } duracion)
                errores[nameof(dto.DuracionDias)] = "Falta la duración del tratamiento.";
            else if (duracion < 1 || duracion > DuracionMaximaDias)
                errores[nameof(dto.DuracionDias)] = $"La duración debe estar entre 1 y {DuracionMaximaDias} días.";
            else
                datos.DuracionDias = duracion;

            if (dto.FechaInicio is not { } inicio)
                errores[nameof(dto.FechaInicio)] = "Falta la fecha de inicio.";
            else if (inicio < hoy.AddDays(-DiasAtrasMaximoInicio) || inicio > hoy.AddDays(DiasAdelanteMaximoInicio))
                errores[nameof(dto.FechaInicio)] =
                    $"La fecha de inicio debe estar entre {hoy.AddDays(-DiasAtrasMaximoInicio):dd/MM/yyyy} y {hoy.AddDays(DiasAdelanteMaximoInicio):dd/MM/yyyy}.";
            else
                datos.FechaInicio = inicio;

            if (dto.PrecioPorEntrega is not { } precio)
                errores[nameof(dto.PrecioPorEntrega)] = "Falta el precio por entrega.";
            else if (precio <= 0 || precio > PrecioMaximo)
                errores[nameof(dto.PrecioPorEntrega)] = "El precio por entrega debe ser mayor que 0.";
            else
                datos.PrecioPorEntrega = precio;

            if (indicaciones.Length > Receta.IndicacionesMaxLength)
                errores[nameof(dto.Indicaciones)] = $"Las indicaciones no pueden superar los {Receta.IndicacionesMaxLength} caracteres.";

            if (errores.Count > 0) return errores;

            // RF-04: primera reposición según lo que alcanza cada entrega y la duración del tratamiento.
            datos.DiasPorEntrega = PosologiaReceta.DiasPorEntrega(datos.DosisCantidad, datos.FrecuenciaHoras, datos.CantidadPorEntrega);
            datos.PrimeraReposicion = datos.FechaInicio.AddDays(datos.DiasPorEntrega);
            var fin = datos.FechaInicio.AddDays(datos.DuracionDias);

            if (datos.DiasPorEntrega < 1)
                errores[nameof(dto.CantidadPorEntrega)] = "La cantidad por entrega no alcanza ni para un día de tratamiento con esa dosis y frecuencia.";
            else if (datos.PrimeraReposicion >= fin)
                errores[nameof(dto.DuracionDias)] =
                    $"Una entrega alcanza para {datos.DiasPorEntrega} días y cubre todo el tratamiento de {datos.DuracionDias} días; " +
                    "no hace falta una suscripción de reposición.";
            else if (datos.PrimeraReposicion < hoy)
                errores[nameof(dto.FechaInicio)] =
                    $"Con esa fecha de inicio la primera reposición ({datos.PrimeraReposicion:dd/MM/yyyy}) ya pasó. Revise la fecha de inicio.";

            return errores;
        }
        #endregion
    }
}
