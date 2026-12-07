using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FinandinaMonitor.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinandinaMonitor.Infrastructure.Services
{
    public class ServicioMonitoreado
    {
        public string Nombre { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Puerto { get; set; }
        public string SwaggerUrl { get; set; } = string.Empty;
    }

    /// <summary>
    /// Verifica, cada <see cref="IntervaloVerificacion"/>, si los servicios externos configurados están
    /// disponibles. La verificación es SOLO una conexión TCP al puerto (sin enviar ni leer datos HTTP):
    /// confirma que el servicio está en pie sin ejecutar ninguna petición real contra la API.
    /// </summary>
    public class DisponibilidadServiciosBackgroundService : BackgroundService
    {
        private static readonly TimeSpan IntervaloVerificacion = TimeSpan.FromSeconds(60);
        private static readonly TimeSpan TimeoutConexion = TimeSpan.FromSeconds(5);

        private readonly IDisponibilidadServiciosStore _store;
        private readonly ILogger<DisponibilidadServiciosBackgroundService> _logger;
        private readonly List<ServicioMonitoreado> _servicios;

        public DisponibilidadServiciosBackgroundService(
            IDisponibilidadServiciosStore store,
            IConfiguration configuration,
            ILogger<DisponibilidadServiciosBackgroundService> logger)
        {
            _store = store;
            _logger = logger;
            _servicios = CargarServicios(configuration);
        }

        private static List<ServicioMonitoreado> CargarServicios(IConfiguration configuration)
        {
            var configurados = configuration.GetSection("MonitoreoServiciosExternos").Get<List<ServicioMonitoreado>>();
            if (configurados is { Count: > 0 })
            {
                return configurados;
            }

            // Valores por defecto si no hay configuración explícita.
            return new List<ServicioMonitoreado>
            {
                new() { Nombre = "API 4020", Host = "10.240.1.117", Puerto = 4020, SwaggerUrl = "https://10.240.1.117:4020/swagger/index.html" },
                new() { Nombre = "API 4021", Host = "10.240.1.117", Puerto = 4021, SwaggerUrl = "https://10.240.1.117:4021/swagger/index.html" },
                new() { Nombre = "API Signature (4022)", Host = "10.240.1.117", Puerto = 4022, SwaggerUrl = "https://10.240.1.117:4022/swagger/index.html" },
                new() { Nombre = "API Management (4023)", Host = "10.240.1.117", Puerto = 4023, SwaggerUrl = "https://10.240.1.117:4023/swagger/index.html" },
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                foreach (var servicio in _servicios)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    await VerificarAsync(servicio);
                }

                try
                {
                    await Task.Delay(IntervaloVerificacion, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // La aplicación se está deteniendo.
                }
            }
        }

        private async Task VerificarAsync(ServicioMonitoreado servicio)
        {
            using var tcpClient = new TcpClient();
            using var cts = new CancellationTokenSource(TimeoutConexion);
            var cronometro = Stopwatch.StartNew();

            try
            {
                // Solo abre la conexión TCP y la cierra de inmediato: no se envía ningún byte HTTP.
                await tcpClient.ConnectAsync(servicio.Host, servicio.Puerto, cts.Token);
                cronometro.Stop();
                _store.Actualizar(servicio.Nombre, servicio.Host, servicio.Puerto, servicio.SwaggerUrl, disponible: true, cronometro.ElapsedMilliseconds, error: null);
            }
            catch (Exception ex)
            {
                cronometro.Stop();
                var mensaje = ex is OperationCanceledException ? "Timeout de conexión" : ex.Message;
                _store.Actualizar(servicio.Nombre, servicio.Host, servicio.Puerto, servicio.SwaggerUrl, disponible: false, cronometro.ElapsedMilliseconds, error: mensaje);
                _logger.LogWarning("Servicio externo no disponible: {Nombre} ({Host}:{Puerto}) - {Error}", servicio.Nombre, servicio.Host, servicio.Puerto, mensaje);
            }
        }
    }
}
