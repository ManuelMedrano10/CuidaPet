using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Repositories;
using CuidapetApp.Data.Services;
using CuidapetApp.Data.Services.Integraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CuidapetApp.Data
{
    public static class ServiceRegistration
    {
        public static void AddDataServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Configurations
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            #endregion

            #region Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITutorService, TutorService>();
            services.AddScoped<IMascotaService, MascotaService>();
            services.AddScoped<IInventarioService, InventarioService>();

            //HU-001: Renovación de tratamiento continuo desde WhatsApp
            services.AddSingleton<IFechaActual, FechaActualLocal>();
            services.AddScoped<IRecordatorioService, RecordatorioService>();
            services.AddScoped<IRenovacionService, RenovacionService>();
            services.AddScoped<IPedidoService, PedidoService>();

            //HU-003: Recetas de tratamientos continuos
            services.AddScoped<IRecetaService, RecetaService>();
            #endregion

            // HU-004: Seguimiento de renovaciones pendientes
            services.AddScoped<ISeguimientoService, SeguimientoService>();

            #region Integraciones (simuladas: cambiar aquí por las implementaciones reales)
            services.AddScoped<IWhatsAppSender, WhatsAppSimuladoSender>();
            services.AddSingleton<AzulCardNetSimulada>();
            services.AddSingleton<IPasarelaPago>(sp => sp.GetRequiredService<AzulCardNetSimulada>());
            #endregion
        }

        public static void AddPersistence(this IServiceCollection services)
        {
            #region Context
            services.AddDbContext<CuidapetContext>(opt => opt.UseInMemoryDatabase("CuidapetDb"));
            #endregion

            #region Repositories
            services.AddTransient(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<ITutorRepository, TutorRepository>();
            services.AddTransient<IMascotaRepository, MascotaRepository>();
            services.AddTransient<IInventarioRepository, InventarioRepository>();
            services.AddTransient<ISuscripcionRepository, SuscripcionRepository>();
            services.AddTransient<IPedidoRepository, PedidoRepository>();
            services.AddTransient<IRecetaRepository, RecetaRepository>();
            services.AddTransient<ISeguimientoRepository, SeguimientoRepository>();
            #endregion
        }
    }
}
