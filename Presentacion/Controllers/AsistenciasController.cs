using System;
using Microsoft.AspNetCore.Mvc;
using AsistenciaAPI.Interfaces;

namespace AsistenciaAPI.Presentacion.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    public class AsistenciasController : ControllerBase
    {
        private readonly IAsistenciaService _asistenciaService;

        public AsistenciasController(IAsistenciaService asistenciaService)
        {
            _asistenciaService = asistenciaService;
        }

        [HttpPost("registrar")]
        public IActionResult PostRegistrarClase([FromBody] RegistrarClaseRequest request)
        {
            _asistenciaService.AgregarRegistro(request.Fecha, request.Presentes, request.Ausentes);
            return Ok(new { Mensaje = "Clase registrada exitosamente." });
        }

        [HttpGet("estadisticas")]
        public IActionResult GetEstadisticas()
        {
            var estadisticas = _asistenciaService.obtenerEstadisticas();
            return Ok(estadisticas);
        }

        public class RegistrarClaseRequest
        {
            public DateOnly Fecha { get; set; }
            public int Presentes { get; set; }
            public int Ausentes { get; set; }
        }
    }
}