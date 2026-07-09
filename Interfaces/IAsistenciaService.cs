using System;
using AsistenciaAPI.Aplicacion.DTOs;

namespace AsistenciaAPI.Interfaces
{
    public interface IAsistenciaService
    {
        void AgregarRegistro (DateOnly fecha, int presentes, int ausentes);
        EstadisticasAsistenciaDTO obtenerEstadisticas();
    }
}