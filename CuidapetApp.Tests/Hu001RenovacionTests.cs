using CuidapetApp.Data.Entities.Enums;
using CuidapetApp.Data.Services;
using CuidapetApp.Data.Services.Integraciones;

namespace CuidapetApp.Tests
{
    /// <summary>Una prueba (o más) por cada criterio de aceptación de la HU-001.</summary>
    public class Hu001RenovacionTests
    {
        #region Criterio 1: Envío del recordatorio
        [Fact]
        public async Task Criterio1_Faltando3Dias_EnviaWhatsAppConMascotaTratamientoYEnlace()
        {
            using var e = new EscenarioHu001();

            var token = await e.EnviarPrimerRecordatorioAsync();

            var mensaje = Assert.Single(e.Mensajes());
            Assert.Equal(EscenarioHu001.TelefonoTutor, mensaje.Telefono);
            Assert.Contains("Toby", mensaje.Texto);
            Assert.Contains("Desparasitante mensual", mensaje.Texto);
            Assert.Contains("https://cuidapet.test/r/" + token, mensaje.Texto);
        }

        [Fact]
        public async Task Criterio1_AntesDe3Dias_NoEnviaNada()
        {
            using var e = new EscenarioHu001();

            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(-4));

            Assert.Empty(e.Mensajes());
        }

        [Fact]
        public async Task Criterio1_EjecutarVariasVecesElMismoDia_NoDuplicaElRecordatorio()
        {
            using var e = new EscenarioHu001();
            var dia = e.FechaReposicion.AddDays(-3);

            await e.Recordatorios.ProcesarAsync(dia);
            await e.Recordatorios.ProcesarAsync(dia);
            await e.Recordatorios.ProcesarAsync(dia.AddDays(1));

            Assert.Single(e.Mensajes());
            Assert.Single(e.Context.EnlacesRenovacion);
        }

        [Fact]
        public async Task ReglaNegocio_RecetaVencida_NoEnviaRecordatorio()
        {
            using var e = new EscenarioHu001();
            e.Suscripcion.FechaFin = EscenarioHu001.FechaBase.AddDays(-1).ToDateTime(TimeOnly.MinValue);
            e.Context.SaveChanges();

            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(-3));

            Assert.Empty(e.Mensajes());
        }
        #endregion

        #region Criterio 2: Renovación y pago exitoso
        [Fact]
        public async Task Criterio2_ResumenMuestraMascotaProductoDosisYPrecio()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();

            var resumen = await e.Renovacion.GetResumenAsync(token);

            Assert.True(resumen.Disponible);
            Assert.Equal("Toby", resumen.MascotaNombre);
            Assert.Equal("Desparasitante oral 20-40 kg", resumen.Producto);
            Assert.Equal("1 tableta cada 30 días", resumen.Dosis);
            Assert.Equal(1250m, resumen.Precio);
        }

        [Fact]
        public async Task Criterio2_PagoAprobado_PedidoPagadoConfirmacionYProximaReposicion()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();

            var resultado = await e.PagarAsync(token, AzulCardNetSimulada.TarjetaAprobada);

            Assert.False(resultado.HasError, resultado.Error);

            var pedido = Assert.Single(e.Context.Pedidos);
            Assert.Equal(EstadoPedido.Pagado, pedido.Estado);
            Assert.Equal(TipoEntrega.Domicilio, pedido.TipoEntrega);
            Assert.Equal(resultado.NumeroPedido, pedido.Numero);

            // Registrado en el panel de la clínica.
            Assert.Contains(e.Context.NotificacionesClinica,
                n => n.Tipo == TipoNotificacionClinica.PedidoPagado && n.PedidoId == pedido.Id);

            // Confirmación por WhatsApp con número de pedido y fecha de entrega.
            var confirmacion = e.Mensajes().Last();
            Assert.Contains(pedido.Numero, confirmacion.Texto);
            Assert.Contains(FormatoLocal.Fecha(pedido.FechaEntrega), confirmacion.Texto);

            // RF-06: próxima reposición = fecha anterior + frecuencia.
            Assert.Equal(e.FechaReposicion.AddDays(30), e.Suscripcion.FechaReposicion);
            Assert.Equal(e.FechaReposicion.AddDays(30), resultado.ProximaReposicion);

            // No se guarda ningún dato de tarjeta.
            var pago = Assert.Single(e.Context.Pagos);
            Assert.True(pago.Aprobado);
            Assert.DoesNotContain(e.Context.Pagos, p => p.Referencia.Contains("4111") || (p.CodigoAutorizacion ?? "").Contains("4111"));
        }

        [Fact]
        public async Task Criterio2_RecargarLaPaginaDeRetorno_NoDuplicaElPago()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();
            await e.PagarAsync(token, AzulCardNetSimulada.TarjetaAprobada);
            var sesionId = e.Context.Pagos.Single().Referencia;

            var otraVez = await e.Renovacion.ConfirmarPagoAsync(sesionId);

            Assert.False(otraVez.HasError);
            Assert.Single(e.Context.Pagos);
            Assert.Equal(e.FechaReposicion.AddDays(30), e.Suscripcion.FechaReposicion);
        }

        [Fact]
        public async Task Rf03_EntregaADomicilioSinDireccionOFechaPasada_EsRechazada()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();

            var sinDireccion = e.EntregaDomicilio(token);
            sinDireccion.DireccionEntrega = "  ";
            sinDireccion.FechaEntrega = e.Fecha.Hoy;

            var resultado = await e.Renovacion.IniciarPagoAsync(sinDireccion, "https://x/retorno", "https://x/cancelar");

            Assert.True(resultado.HasError);
            Assert.Contains("DireccionEntrega", resultado.Errores.Keys);
            Assert.Contains("FechaEntrega", resultado.Errores.Keys);
            Assert.Empty(e.Context.Pedidos);
        }
        #endregion

        #region Criterio 3: Pago rechazado
        [Fact]
        public async Task Criterio3_PagoRechazado_NoQuedaPagadoYPermiteReintentar()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();

            var rechazo = await e.PagarAsync(token, AzulCardNetSimulada.TarjetaRechazada);

            Assert.True(rechazo.HasError);
            Assert.True(rechazo.PagoRechazado);
            Assert.Equal(token, rechazo.Token);
            Assert.Equal(EstadoPedido.PendientePago, e.Context.Pedidos.Single().Estado);
            Assert.Equal(e.FechaReposicion, e.Suscripcion.FechaReposicion);
            Assert.True((await e.Renovacion.GetResumenAsync(token)).Disponible);

            var reintento = await e.PagarAsync(token, AzulCardNetSimulada.TarjetaAprobada);

            Assert.False(reintento.HasError, reintento.Error);
            var pedido = Assert.Single(e.Context.Pedidos);
            Assert.Equal(EstadoPedido.Pagado, pedido.Estado);
            Assert.Equal(2, e.Context.Pagos.Count());
        }

        [Fact]
        public async Task Criterio3_ClienteCancelaEnLaPasarela_NoQuedaPagado()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();
            var inicio = await e.Renovacion.IniciarPagoAsync(e.EntregaDomicilio(token), "https://x/retorno", "https://x/cancelar");

            var resultado = await e.Renovacion.ConfirmarPagoAsync(inicio.UrlPago!.Split('/').Last());

            Assert.True(resultado.PagoRechazado);
            Assert.Equal(EstadoPedido.PendientePago, e.Context.Pedidos.Single().Estado);
        }
        #endregion

        #region Criterio 4: Cliente no renueva a tiempo
        [Fact]
        public async Task Criterio4_SinRenovar_SegundoRecordatorioConMismoEnlaceYLuegoRenovacionPendiente()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();

            // Día de la reposición: segundo recordatorio con el mismo enlace.
            await e.Recordatorios.ProcesarAsync(e.FechaReposicion);
            var mensajes = e.Mensajes();
            Assert.Equal(2, mensajes.Count);
            Assert.Contains("https://cuidapet.test/r/" + token, mensajes[1].Texto);
            Assert.Single(e.Context.EnlacesRenovacion);

            // Un día después: todavía dentro del plazo, no se avisa a la clínica.
            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(1));
            Assert.False(e.Suscripcion.RenovacionPendiente);
            Assert.Empty(e.Context.NotificacionesClinica);

            // Pasados 2 días: renovación pendiente y aviso en el panel.
            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(2));
            Assert.True(e.Suscripcion.RenovacionPendiente);
            Assert.Single(e.Context.NotificacionesClinica, n => n.Tipo == TipoNotificacionClinica.RenovacionPendiente);

            // Regla de negocio: máximo dos recordatorios por fecha de reposición.
            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(5));
            Assert.Equal(2, e.Mensajes().Count);
            Assert.Single(e.Context.NotificacionesClinica);
        }

        [Fact]
        public async Task Criterio4_RenuevaConAtraso_QuitaLaMarcaYCalculaDesdeHoy()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();
            await e.Recordatorios.ProcesarAsync(e.FechaReposicion.AddDays(2));
            Assert.True(e.Suscripcion.RenovacionPendiente);

            e.Fecha.Hoy = e.FechaReposicion.AddDays(4);
            var resultado = await e.PagarAsync(token, AzulCardNetSimulada.TarjetaAprobada);

            Assert.False(resultado.HasError, resultado.Error);
            Assert.False(e.Suscripcion.RenovacionPendiente);
            Assert.Equal(e.Fecha.Hoy.AddDays(30), e.Suscripcion.FechaReposicion);
        }
        #endregion

        #region Criterio 5: Enlace vencido o ya utilizado
        [Fact]
        public async Task Criterio5_EnlaceYaUtilizado_NoPermiteOtraCompraYMuestraContacto()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();
            await e.PagarAsync(token, AzulCardNetSimulada.TarjetaAprobada);

            var resumen = await e.Renovacion.GetResumenAsync(token);
            Assert.False(resumen.Disponible);
            Assert.Equal(RenovacionService.EnlaceUsado, resumen.MotivoNoDisponible);
            Assert.Equal("809-555-0100", resumen.ClinicaTelefono);
            Assert.Equal("Calle 1, Santo Domingo", resumen.ClinicaDireccion);

            var intento = await e.Renovacion.IniciarPagoAsync(e.EntregaDomicilio(token), "https://x/retorno", "https://x/cancelar");
            Assert.True(intento.EnlaceNoDisponible);
            Assert.Single(e.Context.Pedidos);
        }

        [Fact]
        public async Task Criterio5_SuscripcionCancelada_NoPermiteComprar()
        {
            using var e = new EscenarioHu001();
            var token = await e.EnviarPrimerRecordatorioAsync();
            e.Suscripcion.Estado = EstadoSuscripcion.Cancelada;
            e.Context.SaveChanges();

            var resumen = await e.Renovacion.GetResumenAsync(token);

            Assert.False(resumen.Disponible);
            Assert.Equal(RenovacionService.SuscripcionCancelada, resumen.MotivoNoDisponible);
            Assert.Equal("Clínica Demo", resumen.ClinicaNombre);
        }

        [Fact]
        public async Task Criterio5_EnlaceInexistente_NoDisponible()
        {
            using var e = new EscenarioHu001();

            var resumen = await e.Renovacion.GetResumenAsync("no-existe");

            Assert.False(resumen.Disponible);
            Assert.Equal(RenovacionService.EnlaceInexistente, resumen.MotivoNoDisponible);
        }
        #endregion

        #region Pasarela simulada
        [Theory]
        [InlineData("1234 5678 9012 3456", "12/30", "123")] // Luhn inválido
        [InlineData("4111 1111 1111 1111", "01/20", "123")] // vencida
        [InlineData("4111 1111 1111 1111", "12/30", "12")]  // CVV corto
        public void Pasarela_DatosDeTarjetaInvalidos_PideCorregir(string tarjeta, string vence, string cvv)
        {
            var pasarela = new AzulCardNetSimulada();
            var sesion = pasarela.CrearSesion(new SolicitudPago { PedidoId = 1, Monto = 10m });

            var resultado = pasarela.Procesar(sesion.Id, tarjeta, vence, cvv, EscenarioHu001.FechaBase, out var error);

            Assert.Null(resultado);
            Assert.NotNull(error);
            Assert.Null(pasarela.ConsultarResultado(sesion.Id));
        }
        #endregion
    }
}
