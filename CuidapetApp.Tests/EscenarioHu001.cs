using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Repositories;
using CuidapetApp.Data.Services;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace CuidapetApp.Tests
{
    /// <summary>Fecha controlada por la prueba.</summary>
    public class FechaFija : IFechaActual
    {
        public DateOnly Hoy { get; set; }
        public DateTime Ahora => Hoy.ToDateTime(new TimeOnly(10, 0));
    }

    /// <summary>
    /// Arma la base InMemory, los servicios de la HU-001 y una suscripción activa con reposición en 3 días.
    /// </summary>
    public sealed class EscenarioHu001 : IDisposable
    {
        public static readonly DateOnly FechaBase = new(2026, 12, 7);
        public const string TelefonoTutor = "+18095550101";

        public CuidapetContext Context { get; }
        public FechaFija Fecha { get; } = new() { Hoy = FechaBase };
        public AppSettings Settings { get; } = new() { UrlPublica = "https://cuidapet.test" };
        public AzulCardNetSimulada Pasarela { get; } = new();
        public RecordatorioService Recordatorios { get; }
        public RenovacionService Renovacion { get; }
        public Clinica Clinica { get; }
        public Suscripcion Suscripcion { get; }

        /// <summary>Fecha de reposición inicial de la suscripción (FechaBase + 3 días).</summary>
        public DateOnly FechaReposicion { get; }

        public EscenarioHu001()
        {
            Context = new CuidapetContext(new DbContextOptionsBuilder<CuidapetContext>()
                .UseInMemoryDatabase("hu001-" + Guid.NewGuid())
                .Options);

            var suscripciones = new SuscripcionRepository(Context);
            var pedidos = new PedidoRepository(Context);
            var whatsApp = new WhatsAppSimuladoSender(new GenericRepository<MensajeWhatsApp, int>(Context),
                NullLogger<WhatsAppSimuladoSender>.Instance);
            var opciones = Options.Create(Settings);

            Recordatorios = new RecordatorioService(suscripciones, pedidos, whatsApp, opciones,
                NullLogger<RecordatorioService>.Instance);
            Renovacion = new RenovacionService(suscripciones, pedidos, Pasarela, whatsApp, Fecha, opciones,
                NullLogger<RenovacionService>.Instance);

            FechaReposicion = FechaBase.AddDays(3);

            Clinica = new Clinica { Nombre = "Clínica Demo", Telefono = "809-555-0100", Direccion = "Calle 1, Santo Domingo" };
            Suscripcion = new Suscripcion
            {
                Tratamiento = "Desparasitante mensual",
                Producto = "Desparasitante oral 20-40 kg",
                Dosis = "1 tableta cada 30 días",
                Precio = 1250m,
                FrecuenciaDias = 30,
                FechaReposicion = FechaReposicion,
                FechaInicio = FechaBase.AddDays(-30).ToDateTime(TimeOnly.MinValue),
                FechaFin = FechaBase.AddYears(1).ToDateTime(TimeOnly.MinValue)
            };

            var tutor = new Tutor
            {
                Clinica = Clinica,
                Nombre = "María Fernández",
                TelefonoWhatsApp = TelefonoTutor,
                Mascotas = [new Mascota { Nombre = "Toby", Especie = EspecieMascota.Perro, Suscripciones = [Suscripcion] }]
            };

            Context.Tutores.Add(tutor);
            Context.SaveChanges();
        }

        public List<MensajeWhatsApp> Mensajes() => Context.MensajesWhatsApp.OrderBy(m => m.Id).ToList();

        public string TokenActual() => Context.EnlacesRenovacion.OrderByDescending(e => e.Id).First().Token;

        /// <summary>Envía el primer recordatorio y devuelve el token del enlace.</summary>
        public async Task<string> EnviarPrimerRecordatorioAsync()
        {
            Fecha.Hoy = FechaReposicion.AddDays(-3);
            await Recordatorios.ProcesarAsync(Fecha.Hoy);
            return TokenActual();
        }

        public Data.Entities.Dtos.RenovacionEntregaRequestDto EntregaDomicilio(string token) => new()
        {
            Token = token,
            TipoEntrega = TipoEntrega.Domicilio,
            DireccionEntrega = "Calle Duarte 10, Santiago",
            FechaEntrega = Fecha.Hoy.AddDays(2)
        };

        /// <summary>Inicia el pago, paga en la pasarela simulada con la tarjeta indicada y confirma el retorno.</summary>
        public async Task<Data.Entities.Dtos.RenovacionResponseDto> PagarAsync(string token, string tarjeta)
        {
            var inicio = await Renovacion.IniciarPagoAsync(EntregaDomicilio(token), "https://cuidapet.test/Renovacion/Retorno",
                "https://cuidapet.test/r/" + token);
            Assert.False(inicio.HasError, inicio.Error);

            var sesionId = inicio.UrlPago!.Split('/').Last();
            var resultado = Pasarela.Procesar(sesionId, tarjeta, "12/30", "123", Fecha.Hoy, out var error);
            Assert.Null(error);
            Assert.NotNull(resultado);

            return await Renovacion.ConfirmarPagoAsync(sesionId);
        }

        public void Dispose() => Context.Dispose();
    }
}
