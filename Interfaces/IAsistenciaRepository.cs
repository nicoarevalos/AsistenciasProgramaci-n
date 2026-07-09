using System.Collections.Generic;
using AsistenciaAPI.Dominio;

namespace AsistenciaAPI.Interfaces
{
    public interface IAsistenciaRepository
    {
        void RegistrarClase(Registro clase);
        List<Registro> ObtenerRegistros();
    }
}