using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using FinandinaMonitor.Domain.Entities;
using FinandinaMonitor.Domain.Helpers;
using FinandinaMonitor.Domain.Interfaces;

namespace FinandinaMonitor.Application.Services
{
    /// <summary>
    /// Almacén en memoria (singleton) del último resultado de disponibilidad de cada servicio externo monitoreado.
    /// </summary>
    public class DisponibilidadServiciosStore : IDisponibilidadServiciosStore
    {
        private readonly ConcurrentDictionary<string, EstadoServicioExterno> _items = new();

        public void Actualizar(string nombre, string host, int puerto, string swaggerUrl, bool disponible, long tiempoRespuestaMs, string? error)
        {
            _items[nombre] = new EstadoServicioExterno
            {
                Nombre = nombre,
                Host = host,
                Puerto = puerto,
                SwaggerUrl = swaggerUrl,
                Disponible = disponible,
                TiempoRespuestaMs = tiempoRespuestaMs,
                UltimoError = error,
                UltimaVerificacion = HoraLocal.Ahora
            };
        }

        public IReadOnlyList<EstadoServicioExterno> ObtenerEstados()
        {
            return _items.Values.OrderBy(i => i.Puerto).ToList();
        }
    }
}
