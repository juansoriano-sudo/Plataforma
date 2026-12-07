using System;

namespace FinandinaMonitor.Domain.Entities
{
    /// <summary>
    /// Resultado de la última verificación de disponibilidad de un servicio externo
    /// (solo conexión TCP al puerto, sin enviar ninguna petición HTTP).
    /// </summary>
    public class EstadoServicioExterno
    {
        public string Nombre { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Puerto { get; set; }
        public string SwaggerUrl { get; set; } = string.Empty;

        public bool Disponible { get; set; }
        public long TiempoRespuestaMs { get; set; }
        public string? UltimoError { get; set; }
        public DateTime UltimaVerificacion { get; set; }
    }
}
