using System;
using System.Linq;
using AsistenciaAPI.Dominio;
using AsistenciaAPI.Interfaces;
using AsistenciaAPI.Aplicacion.DTOs;

namespace AsistenciaAPI.Aplicacion.Servicios
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IAsistenciaRepository _repository;

        public AsistenciaService(IAsistenciaRepository repository)
        {
            _repository = repository;
        }

        public void AgregarRegistro(DateOnly fecha, int presentes, int ausentes)
        {
            var nuevaClase = new Registro
            {
                Id = Guid.NewGuid(),
                Fecha = fecha,
                CantidadPresentes = presentes,
                CantidadAusentes = ausentes
            };

            _repository.RegistrarClase(nuevaClase);
        }

        public EstadisticasAsistenciaDTO obtenerEstadisticas()
        {
            var clases = _repository.ObtenerRegistros();

            int totalClases = clases.Count;
            int totalPresentes = clases.Sum(c => c.CantidadPresentes);
            int totalAusentes = clases.Sum(c => c.CantidadAusentes);
            int totalAsistencias = totalPresentes + totalAusentes;

            double porcentajePresentes = totalAsistencias > 0 ? ((double)totalPresentes / totalAsistencias) * 100 : 0;
            double porcentajeAusentes = totalAsistencias > 0 ? ((double)totalAusentes / totalAsistencias) * 100 : 0;

            return new EstadisticasAsistenciaDTO
            {
                TotalClasesAsistidas = totalClases,
                PorcentajePresentes = Math.Round(porcentajePresentes, 2),
                PorcentajeAusentes = Math.Round (porcentajeAusentes, 2),
                DetalleClases = clases
            };
        }
    }
}