
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class SeguimientoService : ISeguimientoService
    {
        private readonly ISeguimientoRepository _repository;
        private readonly ICurrentUser _currentUser;
        private readonly IFechaActual _fecha;
        private readonly ILogger<SeguimientoService> _logger;

        public SeguimientoService(
            ISeguimientoRepository repository,
            ICurrentUser currentUser,
            IFechaActual fecha,
            ILogger<SeguimientoService> logger)
        {
            _repository = repository;
            _currentUser = currentUser;
            _fecha = fecha;
            _logger = logger;
        }

        // RF-01, RF-02 y RF-03
        public async Task<List<RenovacionPendienteDto>> GetPendientesAsync(
            int? diasMinimos = null,
            int? diasMaximos = null)
        {
            if (_currentUser.ClinicaId is not int clinicaId)
                return [];

            if (diasMinimos < 0 || diasMaximos < 0)
                return [];

            if (diasMinimos.HasValue &&
                diasMaximos.HasValue &&
                diasMinimos.Value > diasMaximos.Value)
                return [];

            var suscripciones =
                await _repository.GetPendientesAsync(clinicaId);

            var resultado = suscripciones
                .Select(s =>
                {
                    var diasAtraso = Math.Max(
                        0,
                        _fecha.Hoy.DayNumber -
                        s.FechaReposicion.DayNumber);

                    return new RenovacionPendienteDto
                    {
                        SuscripcionId = s.Id,
                        TutorNombre = s.Mascota!.Tutor!.Nombre,
                        MascotaNombre = s.Mascota.Nombre,
                        Tratamiento = s.Tratamiento,
                        Telefono = s.Mascota.Tutor.TelefonoWhatsApp,
                        FechaReposicion = s.FechaReposicion,
                        DiasAtraso = diasAtraso
                    };
                })
                .Where(s =>
                    (!diasMinimos.HasValue ||
                     s.DiasAtraso >= diasMinimos.Value) &&
                    (!diasMaximos.HasValue ||
                     s.DiasAtraso <= diasMaximos.Value))
                .OrderByDescending(s => s.DiasAtraso)
                .ToList();

            return resultado;
        }

        // RF-04
        public async Task<SeguimientoResponseDto> RegistrarAsync(
            SeguimientoRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId ||
                _currentUser.UserId is not int userId)
            {
                return SeguimientoResponseDto.Fail(
                    "No se pudo identificar al usuario o su clínica.");
            }

            if (dto.SuscripcionId <= 0)
                return SeguimientoResponseDto.Fail(
                    "La suscripción indicada no es válida.");

            if (!Enum.IsDefined(typeof(MedioContacto), dto.MedioContacto))
                return SeguimientoResponseDto.Fail(
                    "El medio de contacto no es válido.");

            if (!Enum.IsDefined(typeof(ResultadoSeguimiento), dto.Resultado))
                return SeguimientoResponseDto.Fail(
                    "El resultado del seguimiento no es válido.");

            if (dto.Observaciones?.Length >
                Seguimiento.ObservacionesMaxLength)
            {
                return SeguimientoResponseDto.Fail(
                    $"Las observaciones no pueden superar los " +
                    $"{Seguimiento.ObservacionesMaxLength} caracteres.");
            }

            var suscripcion =
                await _repository.GetPendienteByIdAsync(
                    clinicaId,
                    dto.SuscripcionId);

            if (suscripcion is null)
            {
                return SeguimientoResponseDto.Fail(
                    "La suscripción no existe o no está pendiente en su clínica.");
            }

            var seguimiento = new Seguimiento
            {
                SuscripcionId = suscripcion.Id,
                UsuarioId = userId,
                Fecha = _fecha.Ahora,
                MedioContacto = dto.MedioContacto,
                Resultado = dto.Resultado,
                Observaciones = string.IsNullOrWhiteSpace(dto.Observaciones)
                    ? null
                    : dto.Observaciones.Trim()
            };

            await _repository.AddSeguimientoAsync(seguimiento);
            await _repository.SaveChangesAsync();

            _logger.LogInformation(
                "Seguimiento {SeguimientoId} registrado para la suscripción {SuscripcionId} por el usuario {UserId}.",
                seguimiento.Id,
                suscripcion.Id,
                userId);

            return SeguimientoResponseDto.Success(
                "El seguimiento se registró correctamente.");
        }

        // RF-05
        public async Task<List<SeguimientoHistorialDto>> GetHistorialAsync(
            int suscripcionId)
        {
            if (_currentUser.ClinicaId is not int clinicaId ||
                suscripcionId <= 0)
                return [];

            var historial = await _repository.GetHistorialAsync(
                clinicaId,
                suscripcionId);

            return historial.Select(s => new SeguimientoHistorialDto
            {
                Id = s.Id,
                Fecha = s.Fecha,
                MedioContacto = s.MedioContacto,
                Resultado = s.Resultado,
                Observaciones = s.Observaciones,
                UsuarioNombre = s.Usuario?.FullName ?? "Usuario desconocido"
            }).ToList();
        }

        // RF-06
        public async Task<SeguimientoResponseDto> CancelarAsync(
            int suscripcionId)
        {
            if (_currentUser.ClinicaId is not int clinicaId)
                return SeguimientoResponseDto.Fail(
                    "No se pudo identificar la clínica del usuario.");

            if (suscripcionId <= 0)
                return SeguimientoResponseDto.Fail(
                    "La suscripción indicada no es válida.");

            var suscripcion =
                await _repository.GetPendienteByIdAsync(
                    clinicaId,
                    suscripcionId);

            if (suscripcion is null)
            {
                return SeguimientoResponseDto.Fail(
                    "La suscripción no existe o no está pendiente.");
            }

            suscripcion.Estado = EstadoSuscripcion.Cancelada;
            suscripcion.RenovacionPendiente = false;

            await _repository.SaveChangesAsync();

            _logger.LogInformation(
                "Suscripción {SuscripcionId} cancelada por el usuario {UserId}.",
                suscripcionId,
                _currentUser.UserId);

            return SeguimientoResponseDto.Success(
                "La suscripción fue cancelada correctamente.");
        }
    }
}
