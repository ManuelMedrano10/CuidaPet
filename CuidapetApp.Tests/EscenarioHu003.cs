using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Repositories;
using CuidapetApp.Data.Services;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace CuidapetApp.Tests
{
    /// <summary>Usuario con sesión simulado: la prueba decide con qué rol actúa.</summary>
    public class UsuarioFalso : ICurrentUser
    {
        public bool IsAuthenticated => UserId is not null;
        public int? UserId { get; set; }
        public string? Email { get; set; }
        public UserRole? Role { get; set; }
        public int? ClinicaId { get; set; }

        public void ActuarComo(User user)
        {
            UserId = user.Id;
            Email = user.Email;
            Role = user.Role;
            ClinicaId = user.ClinicaId;
        }
    }

    /// <summary>Clínica con veterinario, administrador, recepcionista y una mascota (Luna) sin recetas.</summary>
    public sealed class EscenarioHu003 : IDisposable
    {
        public static readonly DateOnly Hoy = new(2026, 12, 7);

        public CuidapetContext Context { get; }
        public FechaFija Fecha { get; } = new() { Hoy = Hoy };
        public UsuarioFalso Usuario { get; } = new();
        public AppSettings Settings { get; } = new() { UrlPublica = "https://cuidapet.test" };
        public RecetaService Recetas { get; }
        public RecordatorioService Recordatorios { get; }
        public RenovacionService Renovacion { get; }

        public Clinica Clinica { get; }
        public User Veterinario { get; }
        public User Administrador { get; }
        public User Recepcionista { get; }
        public Mascota Luna { get; }
        public Mascota MascotaOtraClinica { get; }

        public EscenarioHu003()
        {
            Context = new CuidapetContext(new DbContextOptionsBuilder<CuidapetContext>()
                .UseInMemoryDatabase("hu003-" + Guid.NewGuid())
                .Options);

            Clinica = new Clinica { Nombre = "Clínica Demo", Telefono = "809-555-0100" };
            var otraClinica = new Clinica { Nombre = "Otra clínica" };
            Veterinario = Usuario_(Clinica, UserRole.Veterinario, "vet@demo.test", "Laura", "Méndez");
            Administrador = Usuario_(Clinica, UserRole.Administrador, "admin@demo.test", "Ana", "Admin");
            Recepcionista = Usuario_(Clinica, UserRole.Recepcionista, "recepcion@demo.test", "Rosa", "Recepción");

            Luna = new Mascota { Nombre = "Luna", Especie = EspecieMascota.Gato };
            MascotaOtraClinica = new Mascota { Nombre = "Rocky", Especie = EspecieMascota.Perro };

            Context.Users.AddRange(Veterinario, Administrador, Recepcionista);
            Context.Tutores.Add(new Tutor { Clinica = Clinica, Nombre = "María", TelefonoWhatsApp = "+18095550101", Mascotas = [Luna] });
            Context.Tutores.Add(new Tutor { Clinica = otraClinica, Nombre = "Pedro", TelefonoWhatsApp = "+18095550999", Mascotas = [MascotaOtraClinica] });
            Context.SaveChanges();

            var opciones = Options.Create(Settings);
            var suscripciones = new SuscripcionRepository(Context);
            var pedidos = new PedidoRepository(Context);
            var whatsApp = new WhatsAppSimuladoSender(new GenericRepository<MensajeWhatsApp, int>(Context),
                NullLogger<WhatsAppSimuladoSender>.Instance);

            Recetas = new RecetaService(new RecetaRepository(Context), Usuario, Fecha, NullLogger<RecetaService>.Instance);
            Recordatorios = new RecordatorioService(suscripciones, pedidos, whatsApp, opciones, NullLogger<RecordatorioService>.Instance);
            Renovacion = new RenovacionService(suscripciones, pedidos, new AzulCardNetSimulada(), whatsApp, Fecha, opciones,
                NullLogger<RenovacionService>.Instance);

            Usuario.ActuarComo(Veterinario);
        }

        private static User Usuario_(Clinica clinica, UserRole rol, string email, string nombre, string apellido) => new()
        {
            Clinica = clinica,
            Role = rol,
            Email = email,
            Name = nombre,
            LastName = apellido,
            PasswordHash = "x"
        };

        /// <summary>Receta válida: 2 tabletas una vez al día, caja de 60 → 30 días por entrega.</summary>
        public RecetaRequestDto RecetaValida(int? mascotaId = null) => new()
        {
            MascotaId = mascotaId ?? Luna.Id,
            Tratamiento = "Control de artritis",
            Producto = "Condroprotector articular",
            DosisCantidad = 2m,
            Unidad = "tableta",
            FrecuenciaHoras = 24,
            CantidadPorEntrega = 60m,
            DuracionDias = 180,
            FechaInicio = Hoy,
            PrecioPorEntrega = 2150m
        };

        public Suscripcion Suscripcion(int id) => Context.Suscripciones.Single(s => s.Id == id);

        public void Dispose() => Context.Dispose();
    }
}
