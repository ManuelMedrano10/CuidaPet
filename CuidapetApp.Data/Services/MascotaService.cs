using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class MascotaService : IMascotaService
    {
        private const string SinClinica = "Su usuario no está asociado a una clínica. Inicie sesión nuevamente.";
        private const string SinTutor = "No se puede registrar una mascota sin un tutor registrado en la clínica.";
        private const string MascotaNoExiste = "La mascota no existe o no pertenece a su clínica.";

        private readonly IMascotaRepository _mascotaRepository;
        private readonly ITutorRepository _tutorRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<MascotaService> _logger;

        public MascotaService(IMascotaRepository mascotaRepository, ITutorRepository tutorRepository,
            ICurrentUser currentUser, ILogger<MascotaService> logger)
        {
            _mascotaRepository = mascotaRepository;
            _tutorRepository = tutorRepository;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<MascotaListItemDto?> GetByIdAsync(int id)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return null;

            var mascota = await _mascotaRepository.GetByIdWithTutorAsync(id);
            if (mascota?.Tutor is null || mascota.Tutor.ClinicaId != clinicaId) return null;

            return MascotaListItemDto.FromMascota(mascota, HoraLocal.Ahora);
        }

        public async Task<MascotaResponseDto> CreateAsync(MascotaRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return MascotaResponseDto.Fail(SinClinica);

            if (dto.TutorId <= 0 || !await _tutorRepository.ExistsAsync(clinicaId, dto.TutorId))
                return MascotaResponseDto.Fail(SinTutor);

            var errores = Validate(dto, out var datos);
            if (errores.Count > 0) return MascotaResponseDto.Invalid(errores);

            var mascota = new Mascota
            {
                TutorId = dto.TutorId,
                Nombre = datos.Nombre,
                Especie = datos.Especie!.Value,
                Raza = datos.Raza,
                FechaNacimiento = datos.FechaNacimiento,
                PesoKg = datos.PesoKg,
                CreatedAt = DateTime.UtcNow
            };

            await _mascotaRepository.AddAsync(mascota);

            _logger.LogInformation("Mascota {MascotaId} asociada al tutor {TutorId} por el usuario {UserId}.",
                mascota.Id, mascota.TutorId, _currentUser.UserId);

            return MascotaResponseDto.FromMascota(mascota, $"«{mascota.Nombre}» se agregó al perfil del tutor.");
        }

        public async Task<MascotaResponseDto> UpdateAsync(MascotaRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return MascotaResponseDto.Fail(SinClinica);

            var mascota = await _mascotaRepository.GetByIdWithTutorAsync(dto.Id);
            if (mascota?.Tutor is null || mascota.Tutor.ClinicaId != clinicaId)
                return MascotaResponseDto.Fail(MascotaNoExiste);

            if (dto.TutorId != mascota.TutorId)
                return MascotaResponseDto.Fail("La mascota pertenece a otro tutor y no se puede reasignar desde aquí.");

            var errores = Validate(dto, out var datos);
            if (errores.Count > 0) return MascotaResponseDto.Invalid(errores);

            mascota.Nombre = datos.Nombre;
            mascota.Especie = datos.Especie!.Value;
            mascota.Raza = datos.Raza;
            mascota.FechaNacimiento = datos.FechaNacimiento;
            mascota.PesoKg = datos.PesoKg;
            mascota.UpdatedAt = DateTime.UtcNow;

            await _mascotaRepository.SaveChangesAsync();

            _logger.LogInformation("Mascota {MascotaId} actualizada por el usuario {UserId}.", mascota.Id, _currentUser.UserId);

            return MascotaResponseDto.FromMascota(mascota, $"Datos de «{mascota.Nombre}» actualizados correctamente.");
        }

        #region Auxiliares privados
        private static Dictionary<string, string> Validate(MascotaRequestDto dto, out MascotaRequestDto datos)
        {
            var errores = new Dictionary<string, string>();

            var nombre = TextoBusqueda.LimpiarEspacios(dto.Nombre);
            var raza = string.IsNullOrWhiteSpace(dto.Raza) ? null : TextoBusqueda.LimpiarEspacios(dto.Raza);
            var peso = dto.PesoKg.HasValue ? decimal.Round(dto.PesoKg.Value, 2) : (decimal?)null;

            datos = new MascotaRequestDto
            {
                Id = dto.Id,
                TutorId = dto.TutorId,
                Nombre = nombre,
                Especie = dto.Especie,
                Raza = raza,
                FechaNacimiento = dto.FechaNacimiento,
                PesoKg = peso
            };

            if (nombre.Length == 0)
                errores[nameof(MascotaRequestDto.Nombre)] = "El nombre de la mascota es obligatorio.";
            else if (nombre.Length > Mascota.NombreMaxLength)
                errores[nameof(MascotaRequestDto.Nombre)] = $"El nombre no puede superar los {Mascota.NombreMaxLength} caracteres.";

            if (dto.Especie is not EspecieMascota especie || !Enum.IsDefined(especie))
                errores[nameof(MascotaRequestDto.Especie)] = "Seleccione la especie.";

            if (raza is not null && raza.Length > Mascota.RazaMaxLength)
                errores[nameof(MascotaRequestDto.Raza)] = $"La raza no puede superar los {Mascota.RazaMaxLength} caracteres.";

            if (dto.FechaNacimiento is DateOnly nacimiento)
            {
                var hoy = HoraLocal.Hoy;
                if (nacimiento > hoy)
                    errores[nameof(MascotaRequestDto.FechaNacimiento)] = "La fecha de nacimiento no puede ser futura.";
                else if (nacimiento < hoy.AddYears(-Mascota.EdadMaximaAnios))
                    errores[nameof(MascotaRequestDto.FechaNacimiento)] = "Revise la fecha de nacimiento: es demasiado antigua.";
            }

            if (peso is decimal kg && (kg < (decimal)Mascota.PesoMinimoKg || kg > (decimal)Mascota.PesoMaximoKg))
                errores[nameof(MascotaRequestDto.PesoKg)] =
                    $"El peso debe estar entre {Mascota.PesoMinimoKg} y {Mascota.PesoMaximoKg} kg.";

            return errores;
        }
        #endregion
    }
}
