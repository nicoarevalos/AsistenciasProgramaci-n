using System.Collections.Generic;
using AsistenciaAPI.Dominio;

namespace AsistenciaAPI.Aplicacion.DTOs
{
    public class EstadisticasAsistenciaDTO
    {
        public int TotalClasesAsistidas { get; set; }
        public double PorcentajePresentes { get; set; }
        public double PorcentajeAusentes { get; set; }
        public List<Registro> DetalleClases { get; set; }
        = new List<Registro>();
    }
}