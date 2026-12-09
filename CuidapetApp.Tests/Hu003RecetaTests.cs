using CuidapetApp.Data.Entities.Dtos;
using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Services;

namespace CuidapetApp.Tests
{
    /// <summary>Una prueba (o más) por cada criterio de aceptación y regla de negocio de la HU-003.</summary>
    public class Hu003RecetaTests
    {
        #region Criterio 1: Receta registrada y suscripción activa
        [Fact]
        public async Task Criterio1_GuardarReceta_CreaSuscripcionActivaYMuestraPrimeraReposicion()
        {
            using var e = new EscenarioHu003();

            var resultado = await e.Recetas.CreateAsync(e.RecetaValida());

            Assert.False(resultado.HasError, resultado.Error);
            Assert.Equal(EscenarioHu003.Hoy.AddDays(30), resultado.PrimeraReposicion);
            Assert.Contains(EscenarioHu003.Hoy.AddDays(30).ToString("dd/MM/yyyy"), resultado.Message);

            var suscripcion = e.Suscripcion(resultado.SuscripcionId);
            Assert.Equal(EstadoSuscripcion.Activa, suscripcion.Estado);           // RF-03
            Assert.Equal(EscenarioHu003.Hoy.AddDays(30), suscripcion.FechaReposicion);
            Assert.Equal(30, suscripcion.FrecuenciaDias);
            Assert.Equal(2150m, suscripcion.Precio);
            Assert.Equal("2 tabletas una vez al día", suscripcion.Dosis);

            var receta = Assert.Single(e.Context.Recetas);
            Assert.Equal(e.Veterinario.Id, receta.VeterinarioId);                  // RF-02
            Assert.Equal(60m, receta.CantidadPorEntrega);                          // RF-01
            Assert.Equal(180, receta.DuracionDias);
            Assert.Equal(EscenarioHu003.Hoy.AddDays(180).ToDateTime(TimeOnly.MinValue), suscripcion.FechaFin);
        }

        [Theory]
        [InlineData(2, 24, 60, 30)]    // 2 tabletas diarias, caja de 60
        [InlineData(1, 720, 1, 30)]    // 1 tableta mensual
        [InlineData(1, 12, 28, 14)]    // 1 cápsula cada 12 horas, 28 cápsulas
        [InlineData(0.5, 24, 15, 30)]  // media tableta diaria, 15 tabletas
        public void Rf04_DiasPorEntrega_SegunDosisFrecuenciaYCantidad(decimal dosis, int horas, decimal cantidad, int diasEsperados)
        {
            Assert.Equal(diasEsperados, PosologiaReceta.DiasPorEntrega(dosis, horas, cantidad));
        }

        [Fact]
        public async Task Rf04_UnaEntregaCubreTodoElTratamiento_NoCreaSuscripcion()
        {
            using var e = new EscenarioHu003();
            var dto = e.RecetaValida();
            dto.DuracionDias = 20;

            var resultado = await e.Recetas.CreateAsync(dto);

            Assert.True(resultado.HasError);
            Assert.Contains(nameof(RecetaRequestDto.DuracionDias), resultado.Errores.Keys);
            Assert.Empty(e.Context.Suscripciones);
        }

        [Fact]
        public async Task Hu001_SuscripcionCreadaPorReceta_RecibeRecordatorio()
        {
            using var e = new EscenarioHu003();
            var resultado = await e.Recetas.CreateAsync(e.RecetaValida());

            await e.Recordatorios.ProcesarAsync(resultado.PrimeraReposicion!.Value.AddDays(-3));

            var mensaje = Assert.Single(e.Context.MensajesWhatsApp);
            Assert.Contains("Luna", mensaje.Texto);
        }
        #endregion

        #region Criterio 2: Datos incompletos
        [Fact]
        public async Task Criterio2_SinProductoDosisNiFrecuencia_IndicaQueFaltaYNoCreaNada()
        {
            using var e = new EscenarioHu003();
            var dto = e.RecetaValida();
            dto.Producto = "  ";
            dto.DosisCantidad = null;
            dto.FrecuenciaHoras = null;

            var resultado = await e.Recetas.CreateAsync(dto);

            Assert.True(resultado.HasError);
            Assert.Equal("Falta el producto.", resultado.Errores[nameof(RecetaRequestDto.Producto)]);
            Assert.Equal("Falta la dosis.", resultado.Errores[nameof(RecetaRequestDto.DosisCantidad)]);
            Assert.Equal("Falta la frecuencia.", resultado.Errores[nameof(RecetaRequestDto.FrecuenciaHoras)]);
            Assert.Empty(e.Context.Suscripciones);
            Assert.Empty(e.Context.Recetas);
        }
        #endregion

        #region Criterio 3: Mascota no registrada
        [Theory]
        [InlineData(0)]
        [InlineData(9999)]
        public async Task Criterio3_MascotaInexistente_PideRegistrarlaPrimero(int mascotaId)
        {
            using var e = new EscenarioHu003();

            var resultado = await e.Recetas.CreateAsync(e.RecetaValida(mascotaId));

            Assert.True(resultado.MascotaNoRegistrada);
            Assert.Equal(RecetaService.MascotaNoRegistrada, resultado.Error);
            Assert.Empty(e.Context.Recetas);
        }

        [Fact]
        public async Task Criterio3_MascotaDeOtraClinica_SeTrataComoNoRegistrada()
        {
            using var e = new EscenarioHu003();

            var resultado = await e.Recetas.CreateAsync(e.RecetaValida(e.MascotaOtraClinica.Id));

            Assert.True(resultado.MascotaNoRegistrada);
            Assert.Empty(e.Context.Recetas);
        }
        #endregion

        #region Criterio 4: Pausa de la suscripción
        [Fact]
        public async Task Criterio4_Pausar_CambiaEstadoYDejaDeEnviarRecordatoriosYBloqueaEnlace()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            var reposicion = creada.PrimeraReposicion!.Value;

            // Se envía el primer recordatorio (con enlace) y luego el veterinario pausa.
            await e.Recordatorios.ProcesarAsync(reposicion.AddDays(-3));
            var token = e.Context.EnlacesRenovacion.Single().Token;

            var pausa = await e.Recetas.PausarAsync(creada.SuscripcionId, "Cambio de tratamiento");

            Assert.False(pausa.HasError, pausa.Error);
            Assert.Equal(EstadoSuscripcion.Pausada, e.Suscripcion(creada.SuscripcionId).Estado);

            // Ya no recibe el segundo recordatorio ni pasa a "renovación pendiente".
            await e.Recordatorios.ProcesarAsync(reposicion);
            await e.Recordatorios.ProcesarAsync(reposicion.AddDays(2));
            Assert.Single(e.Context.MensajesWhatsApp);
            Assert.Empty(e.Context.NotificacionesClinica);

            // RF-07: el enlace no permite comprar mientras está pausada.
            e.Fecha.Hoy = reposicion.AddDays(-2);
            var resumen = await e.Renovacion.GetResumenAsync(token);
            Assert.False(resumen.Disponible);
            Assert.Equal(RenovacionService.SuscripcionPausada, resumen.MotivoNoDisponible);
        }

        [Fact]
        public async Task Criterio4_Reanudar_VuelveAActiva()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            await e.Recetas.PausarAsync(creada.SuscripcionId, null);

            var reanudada = await e.Recetas.ReanudarAsync(creada.SuscripcionId);

            Assert.False(reanudada.HasError, reanudada.Error);
            Assert.Equal(EstadoSuscripcion.Activa, e.Suscripcion(creada.SuscripcionId).Estado);
        }
        #endregion

        #region Criterio 5: Cancelación de la suscripción
        [Fact]
        public async Task Criterio5_CancelarDesdeActiva_BloqueaEnlaceDeRenovacion()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            await e.Recordatorios.ProcesarAsync(creada.PrimeraReposicion!.Value.AddDays(-3));
            var token = e.Context.EnlacesRenovacion.Single().Token;

            var cancelada = await e.Recetas.CancelarAsync(creada.SuscripcionId, "Tratamiento terminado");

            Assert.False(cancelada.HasError, cancelada.Error);
            Assert.Equal(EstadoSuscripcion.Cancelada, e.Suscripcion(creada.SuscripcionId).Estado);

            var intento = await e.Renovacion.IniciarPagoAsync(new RenovacionEntregaRequestDto
            {
                Token = token,
                TipoEntrega = TipoEntrega.RetiroClinica,
                FechaEntrega = e.Fecha.Hoy.AddDays(1)
            }, "https://x/retorno", "https://x/cancelar");

            Assert.True(intento.EnlaceNoDisponible);
            Assert.Equal(RenovacionService.SuscripcionCancelada, intento.Error);
            Assert.Empty(e.Context.Pedidos);
        }

        [Fact]
        public async Task Criterio5_LaClinicaCancelaDesdePausada_YNoSePuedeReanudar()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            await e.Recetas.PausarAsync(creada.SuscripcionId, null);

            e.Usuario.ActuarComo(e.Administrador);
            var cancelada = await e.Recetas.CancelarAsync(creada.SuscripcionId, null);
            Assert.False(cancelada.HasError, cancelada.Error);

            e.Usuario.ActuarComo(e.Veterinario);
            var reanudar = await e.Recetas.ReanudarAsync(creada.SuscripcionId);
            Assert.True(reanudar.HasError);
            Assert.Equal(EstadoSuscripcion.Cancelada, e.Suscripcion(creada.SuscripcionId).Estado);
        }
        #endregion

        #region Reglas de negocio
        [Theory]
        [InlineData(UserRole.Administrador)]
        [InlineData(UserRole.Recepcionista)]
        public async Task Regla_SoloUnVeterinarioPuedeRegistrarRecetas(UserRole rol)
        {
            using var e = new EscenarioHu003();
            e.Usuario.ActuarComo(rol == UserRole.Administrador ? e.Administrador : e.Recepcionista);

            var resultado = await e.Recetas.CreateAsync(e.RecetaValida());

            Assert.True(resultado.HasError);
            Assert.Equal(RecetaService.SoloVeterinario, resultado.Error);
            Assert.Empty(e.Context.Recetas);
        }

        [Fact]
        public async Task Regla_RecepcionistaNoPuedeCancelar()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());

            e.Usuario.ActuarComo(e.Recepcionista);
            var resultado = await e.Recetas.CancelarAsync(creada.SuscripcionId, null);

            Assert.True(resultado.HasError);
            Assert.Equal(EstadoSuscripcion.Activa, e.Suscripcion(creada.SuscripcionId).Estado);
        }

        [Fact]
        public async Task Regla_UnaSuscripcionPorTratamiento_NoDuplicaElMismoProducto()
        {
            using var e = new EscenarioHu003();
            await e.Recetas.CreateAsync(e.RecetaValida());

            var duplicada = e.RecetaValida();
            duplicada.Producto = "condroprotector ARTICULAR";
            var resultado = await e.Recetas.CreateAsync(duplicada);

            Assert.True(resultado.HasError);
            Assert.Contains(nameof(RecetaRequestDto.Producto), resultado.Errores.Keys);
            Assert.Single(e.Context.Suscripciones);
        }

        [Fact]
        public async Task Regla_TodoCambioGuardaFechaYUsuario()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            await e.Recetas.PausarAsync(creada.SuscripcionId, "Cirugía programada");
            e.Usuario.ActuarComo(e.Administrador);
            await e.Recetas.CancelarAsync(creada.SuscripcionId, null);

            var cambios = e.Context.CambiosSuscripcion.OrderBy(c => c.Id).ToList();
            Assert.Equal([AccionSuscripcion.Creada, AccionSuscripcion.Pausada, AccionSuscripcion.Cancelada],
                cambios.Select(c => c.Accion));
            Assert.Equal([e.Veterinario.Id, e.Veterinario.Id, e.Administrador.Id], cambios.Select(c => c.UserId));
            Assert.Equal("Cirugía programada", cambios[1].Motivo);
            Assert.All(cambios, c => Assert.NotEqual(default, c.Fecha));

            var receta = e.Context.Recetas.Single();
            Assert.Equal(e.Administrador.Id, receta.UpdatedByUserId);
            Assert.NotNull(receta.UpdatedAt);
        }

        [Fact]
        public async Task Rf05_RecetasDeLaMascota_MuestraEstadoVeterinarioEHistorial()
        {
            using var e = new EscenarioHu003();
            var creada = await e.Recetas.CreateAsync(e.RecetaValida());
            await e.Recetas.PausarAsync(creada.SuscripcionId, null);

            var recetas = await e.Recetas.GetRecetasDeMascotaAsync(e.Luna.Id);

            var item = Assert.Single(recetas!.Recetas);
            Assert.Equal(EstadoSuscripcion.Pausada, item.Estado);
            Assert.Equal("Laura Méndez", item.VeterinarioNombre);
            Assert.Equal("60 tabletas", item.CantidadPorEntrega);
            Assert.Equal(2, item.Cambios.Count);
        }

        [Fact]
        public async Task Regla_SoloPersonalDeLaClinica_NoVeRecetasDeOtraClinica()
        {
            using var e = new EscenarioHu003();

            Assert.Null(await e.Recetas.GetRecetasDeMascotaAsync(e.MascotaOtraClinica.Id));
            Assert.DoesNotContain(await e.Recetas.GetMascotasAsync(null), m => m.MascotaId == e.MascotaOtraClinica.Id);
        }
        #endregion
    }
}
