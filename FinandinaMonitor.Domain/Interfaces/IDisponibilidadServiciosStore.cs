using System;
using System.Collections.Generic;
using FinandinaMonitor.Domain.Entities;

namespace FinandinaMonitor.Domain.Interfaces
{
    public interface IDisponibilidadServiciosStore
    {
        void Actualizar(string nombre, string host, int puerto, string swaggerUrl, bool disponible, long tiempoRespuestaMs, string? error);

        IReadOnlyList<EstadoServicioExterno> ObtenerEstados();
    }
}
