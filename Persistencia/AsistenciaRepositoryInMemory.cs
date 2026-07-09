using System.Collections.Generic;
using AsistenciaAPI.Dominio;
using AsistenciaAPI.Interfaces;

namespace AsistenciaAPI.Persistencia
{
    public class AsistenciaRepositoryInMemory : IAsistenciaRepository
    {
        private static readonly List<Registro> _clasesDbContext = new List<Registro>();

        public void RegistrarClase(Registro clase)
        {
            _clasesDbContext.Add(clase);
        }

        public List<Registro> ObtenerRegistros()
        {
            return _clasesDbContext;
        }
    }
}