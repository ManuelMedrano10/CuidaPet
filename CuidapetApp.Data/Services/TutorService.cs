using System.Net.Mail;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace CuidapetApp.Data.Services
{
    public class TutorService : ITutorService
    {
        private const string SinClinica = "Su usuario no está asociado a una clínica. Inicie sesión nuevamente.";
        private const string TutorNoExiste = "El tutor no existe o no pertenece a su clínica.";

        // InMemory no aplica índices únicos. Este candado evita que dos registros simultáneos con el mismo
        // número pasen la validación a la vez (válido mientras la app corra en una sola instancia).
        private static readonly SemaphoreSlim _escritura = new(1, 1);

        private readonly ITutorRepository _tutorRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<TutorService> _logger;

        public TutorService(ITutorRepository tutorRepository, ICurrentUser currentUser, ILogger<TutorService> logger)
        {
            _tutorRepository = tutorRepository;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<List<TutorListItemDto>> SearchAsync(TutorFilterDto filter)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return [];

            var tutores = await _tutorRepository.SearchAsync(clinicaId, filter);
            return tutores.Select(TutorListItemDto.FromTutor).ToList();
        }

        public async Task<TutorPerfilDto?> GetPerfilAsync(int id)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return null;

            var tutor = await _tutorRepository.GetPerfilAsync(clinicaId, id);
            return tutor is null ? null : TutorPerfilDto.FromTutor(tutor, HoraLocal.Ahora);
        }

        public async Task<TutorResponseDto> CreateAsync(TutorRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return TutorResponseDto.Fail(SinClinica);

            var errores = Validate(dto, out var datos);
            if (errores.Count > 0) return TutorResponseDto.Invalid(errores);

            await _escritura.WaitAsync();
            try
            {
                if (await _tutorRepository.ExistsByTelefonoAsync(clinicaId, datos.TelefonoWhatsApp))
                    return TelefonoDuplicado();

                var tutor = new Tutor
                {
                    ClinicaId = clinicaId,
                    Nombre = datos.Nombre,
                    TelefonoWhatsApp = datos.TelefonoWhatsApp,
                    Email = datos.Email,
                    CreatedAt = DateTime.UtcNow
                };

                await _tutorRepository.AddAsync(tutor);

                _logger.LogInformation("Tutor {TutorId} registrado en la clínica {ClinicaId} por el usuario {UserId}.",
                    tutor.Id, clinicaId, _currentUser.UserId);

                return TutorResponseDto.FromTutor(tutor,
                    $"Tutor «{tutor.Nombre}» registrado correctamente. Ya puede agregar sus mascotas.");
            }
            finally
            {
                _escritura.Release();
            }
        }

        public async Task<TutorResponseDto> UpdateAsync(TutorRequestDto dto)
        {
            if (_currentUser.ClinicaId is not int clinicaId) return TutorResponseDto.Fail(SinClinica);

            var errores = Validate(dto, out var datos);
            if (errores.Count > 0) return TutorResponseDto.Invalid(errores);

            await _escritura.WaitAsync();
            try
            {
                var tutor = await _tutorRepository.GetByIdAsync(clinicaId, dto.Id);
                if (tutor is null) return TutorResponseDto.Fail(TutorNoExiste);

                if (await _tutorRepository.ExistsByTelefonoAsync(clinicaId, datos.TelefonoWhatsApp, excludeId: tutor.Id))
                    return TelefonoDuplicado();

                var cambioTelefono = tutor.TelefonoWhatsApp != datos.TelefonoWhatsApp;

                tutor.Nombre = datos.Nombre;
                tutor.TelefonoWhatsApp = datos.TelefonoWhatsApp;
                tutor.Email = datos.Email;
                tutor.UpdatedAt = DateTime.UtcNow;

                await _tutorRepository.SaveChangesAsync();

                _logger.LogInformation("Tutor {TutorId} actualizado por el usuario {UserId}. Cambio de WhatsApp: {CambioTelefono}.",
                    tutor.Id, _currentUser.UserId, cambioTelefono);

                return TutorResponseDto.FromTutor(tutor, cambioTelefono
                    ? "Datos del tutor actualizados. Los próximos recordatorios se enviarán al nuevo número de WhatsApp."
                    : "Datos del tutor actualizados correctamente.");
            }
            finally
            {
                _escritura.Release();
            }
        }

        #region Auxiliares privados
        private static TutorResponseDto TelefonoDuplicado() => TutorResponseDto.Fail(
            nameof(TutorRequestDto.TelefonoWhatsApp),
            "Este número de WhatsApp ya está registrado para otro tutor de la clínica.");

        private static Dictionary<string, string> Validate(TutorRequestDto dto, out TutorRequestDto datos)
        {
            var errores = new Dictionary<string, string>();

            var nombre = TextoBusqueda.LimpiarEspacios(dto.Nombre);
            var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLowerInvariant();
            TelefonoWhatsApp.TryNormalizar(dto.TelefonoWhatsApp, out var telefono);

            datos = new TutorRequestDto
            {
                Id = dto.Id,
                Nombre = nombre,
                TelefonoWhatsApp = telefono,
                Email = email
            };

            if (nombre.Length == 0)
                errores[nameof(TutorRequestDto.Nombre)] = "El nombre del tutor es obligatorio.";
            else if (nombre.Length > Tutor.NombreMaxLength)
                errores[nameof(TutorRequestDto.Nombre)] = $"El nombre no puede superar los {Tutor.NombreMaxLength} caracteres.";

            if (string.IsNullOrWhiteSpace(dto.TelefonoWhatsApp))
                errores[nameof(TutorRequestDto.TelefonoWhatsApp)] = "El teléfono de WhatsApp es obligatorio.";
            else if (telefono.Length == 0)
                errores[nameof(TutorRequestDto.TelefonoWhatsApp)] =
                    $"El teléfono de WhatsApp no tiene un formato válido. {TelefonoWhatsApp.FormatoEsperado}";

            if (email is not null)
            {
                if (email.Length > Tutor.EmailMaxLength)
                    errores[nameof(TutorRequestDto.Email)] = $"El correo no puede superar los {Tutor.EmailMaxLength} caracteres.";
                else if (!EsEmailValido(email))
                    errores[nameof(TutorRequestDto.Email)] = "El correo electrónico no es válido.";
            }

            return errores;
        }

        private static bool EsEmailValido(string email) =>
            MailAddress.TryCreate(email, out var direccion)
            && direccion.Address == email
            && direccion.Host.Contains('.');
        #endregion
    }
}
