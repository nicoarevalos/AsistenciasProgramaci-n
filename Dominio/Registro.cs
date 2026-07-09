using System;

namespace AsistenciaAPI.Dominio
{
    public class Registro
    {
        public Guid Id { get; set; }
        public DateOnly Fecha { get; set; }
        public int CantidadPresentes { get; set; }
        public int CantidadAusentes { get; set; }
    }
}