using System;
using System.Collections.Generic;
using FinandinaMonitor.Domain.Entities;

namespace FinandinaMonitor.Domain.Interfaces
{
    public interface IHistoricoReprocesoStore
    {
        void Registrar(HistoricoReproceso item);

        void MarcarVerificado(Guid id, int estadoFirmaVerificado, int estadoBiometriaVerificado, bool avanzo);

        IReadOnlyList<HistoricoReproceso> ObtenerHistorico();

        IReadOnlyList<HistoricoReproceso> ObtenerPendientesParaVerificar(TimeSpan antiguedadMinima);

        /// <summary>
        /// Indica si ya se registró un reproceso del mismo <paramref name="tipoReproceso"/> para esta solicitud
        /// dentro de la ventana dada (protección contra reprocesos duplicados, por ejemplo doble clic o varios
        /// usuarios a la vez). No bloquea entre tipos distintos (p. ej. "Simple" vs "Avanzado"), ya que usan
        /// APIs distintas y son acciones independientes. Si devuelve true, <paramref name="usuarioAnterior"/>
        /// trae quién lo disparó.
        /// </summary>
        bool FueReprocesadoRecientemente(long idSolicitud, string tipoReproceso, TimeSpan ventana, out string? usuarioAnterior);

        /// <summary>
        /// Elimina las entradas verificadas cuyo tiempo de retención ya expiró.
        /// Devuelve la cantidad de entradas eliminadas.
        /// </summary>
        int EliminarVencidos();
    }
}
